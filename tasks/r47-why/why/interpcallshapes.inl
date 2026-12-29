// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// The functions that INTOP_J_CALL_<n> and call stubs use to call machine code, one for each InterpCallShape. Included in
// interpexec.cpp.

#include "interpcallshapes.h"

#ifdef INTERP_CALL_SHAPES
template <int, typename T> using InterpIndexed = T;

#if defined(HOST_AMD64) && defined(HOST_UNIX)
#include <immintrin.h>

template <InterpCallShape::Result> struct InterpCallResult          { typedef void Type; };
template <> struct InterpCallResult<InterpCallShape::Int>           { typedef int64_t Type; };
template <> struct InterpCallResult<InterpCallShape::Float>         { typedef double Type; };
template <> struct InterpCallResult<InterpCallShape::IntInt>        { struct Type { int64_t first; int64_t second; }; };
template <> struct InterpCallResult<InterpCallShape::FloatFloat>    { struct Type { double first; double second; }; };
template <> struct InterpCallResult<InterpCallShape::IntFloat>      { struct Type { int64_t first; double second; }; };
template <> struct InterpCallResult<InterpCallShape::FloatInt>      { struct Type { double first; int64_t second; }; };

template <int index, typename Ints, typename Floats, typename Unused, typename Stacks> struct InterpShapeCall;

// Vectors are passed on the stack if there is no register left. If there are arguments on the stack, the call gives values
// to the unused floating-point registers too, whatever is in them. A struct instead of a vector would be copied once more.
template <int index, int... I, int... F, int... U, int... S>
struct InterpShapeCall<index, std::integer_sequence<int, I...>, std::integer_sequence<int, F...>, std::integer_sequence<int, U...>,
                       std::integer_sequence<int, S...>>
{
    static constexpr InterpCallShape Shape = InterpCallShape::Decode(index);
    static constexpr int             BufferIndex = (Shape.result == InterpCallShape::Buffer0) ? 0
                                                 : (Shape.result == InterpCallShape::Buffer1) ? 1 : -1;

    typedef typename InterpCallResult<Shape.result>::Type Result;
    typedef Result (*Target)(InterpIndexed<I, int64_t>..., InterpIndexed<F, double>..., InterpIndexed<U, double>..., InterpIndexed<S, __m128i>...);
    typedef Result (*TargetOfPairs)(InterpIndexed<I, int64_t>..., InterpIndexed<F, double>..., InterpIndexed<U, double>..., InterpIndexed<S, __m256i>...);

    static FORCEINLINE int64_t LoadInt(const int8_t* stack, const int32_t* operands, int8_t* result, int i)
    {
        if (i == BufferIndex)
        {
            return (int64_t)result;
        }
        return LoadInterpOperand(stack, operands[((BufferIndex >= 0) && (i > BufferIndex)) ? (i - 1) : i]);
    }

    static FORCEINLINE double LoadFloat(const int8_t* stack, int32_t operand)
    {
        if ((operand & InterpCallShape::FourBytes) != 0)
        {
            return _mm_cvtsd_f64(_mm_castps_pd(_mm_load_ss((const float*)(stack + operand - InterpCallShape::FourBytes))));
        }
        return _mm_cvtsd_f64(_mm_load_sd((const double*)(stack + operand)));
    }

    static FORCEINLINE double AnyValue(int)
    {
        double value;
        __asm__ volatile("" : "=x"(value)); // volatile, or the compiler would copy one value to all registers
        return value;
    }

    static FORCEINLINE __m128i LoadUnit(const int8_t* stack, int32_t operand)
    {
        if ((operand & InterpCallShape::HalfUnit) != 0)
        {
            return _mm_loadl_epi64((const __m128i*)(stack + operand - InterpCallShape::HalfUnit));
        }
        return _mm_loadu_si128((const __m128i*)(stack + operand));
    }

    __attribute__((target("avx"))) static FORCEINLINE __m256i LoadPair(const int8_t* stack, const int32_t* operands)
    {
        // The compiler would replace the intrinsic function for this instruction with two separate writes
        __m256i pair = _mm256_castsi128_si256(LoadUnit(stack, operands[0]));
        if ((operands[1] & InterpCallShape::HalfUnit) != 0)
        {
            __asm__("vinsertf128 $1, %1, %0, %0" : "+x"(pair) : "x"(LoadUnit(stack, operands[1])));
            return pair;
        }
        __asm__("vinsertf128 $1, %1, %0, %0" : "+x"(pair) : "m"(*(const __m128i_u*)(stack + operands[1])));
        return pair;
    }

    template <typename T> static FORCEINLINE void StoreResult(int8_t* result, T value)
    {
        if constexpr (Shape.result == InterpCallShape::FloatFloat)
        {
            // In one piece, because it is often read in one piece afterwards, see InterpCallShape::FourBytes
            _mm_storeu_pd((double*)result, _mm_setr_pd(value.first, value.second));
        }
        else
        {
            memcpy(result, &value, sizeof(value));
        }
    }

    __attribute__((no_stack_protector)) static void Call(PCODE target, const int32_t* operands, int8_t* stack, int8_t* result)
    {
        operands++; // The first one is the number of the shape
        const int32_t* floats = operands + Shape.ints;
        const int32_t* units  = floats + Shape.floats;
        if constexpr (std::is_void_v<Result>)
        {
            ((Target)target)(LoadInt(stack, operands, result, I)..., LoadFloat(stack, floats[F])..., AnyValue(U)..., LoadUnit(stack, units[S])...);
        }
        else
        {
            StoreResult(result, ((Target)target)(LoadInt(stack, operands, result, I)..., LoadFloat(stack, floats[F])..., AnyValue(U)..., LoadUnit(stack, units[S])...));
        }
    }

    __attribute__((target("avx"), no_stack_protector)) static void CallWithPairs(PCODE target, const int32_t* operands, int8_t* stack, int8_t* result)
    {
        operands++; // The first one is the number of the shape
        const int32_t* floats = operands + Shape.ints;
        const int32_t* units  = floats + Shape.floats;
        if constexpr (std::is_void_v<Result>)
        {
            ((TargetOfPairs)target)(LoadInt(stack, operands, result, I)..., LoadFloat(stack, floats[F])..., AnyValue(U)..., LoadPair(stack, units + 2 * S)...);
        }
        else
        {
            StoreResult(result, ((TargetOfPairs)target)(LoadInt(stack, operands, result, I)..., LoadFloat(stack, floats[F])..., AnyValue(U)..., LoadPair(stack, units + 2 * S)...));
        }
    }
};

template <int index> static constexpr InterpShapeCaller GetShapeCaller()
{
    constexpr InterpCallShape shape = InterpCallShape::Decode(index);
    if constexpr (shape.IsSupported())
    {
        typedef InterpShapeCall<index, std::make_integer_sequence<int, shape.ints + (shape.HasBuffer() ? 1 : 0)>,
                                std::make_integer_sequence<int, shape.floats>,
                                std::make_integer_sequence<int, (shape.stackUnits > 0) ? (8 - shape.floats) : 0>,
                                std::make_integer_sequence<int, shape.inPairs ? (shape.stackUnits / 2) : shape.stackUnits>> ShapeCall;
        if constexpr (shape.inPairs)
        {
            return ShapeCall::CallWithPairs;
        }
        else
        {
            return ShapeCall::Call;
        }
    }
    else
    {
        return nullptr;
    }
}

#elif defined(HOST_ARM64)
#include <arm_neon.h>

struct InterpIntResult   { int64_t first; int64_t second; };
struct InterpFloatResult { uint8x16_t values[4]; };
// The caller passes the address for a result in x8 if the type can't be copied.
struct InterpBufferResult
{
    InterpBufferResult() = delete;
    InterpBufferResult(const InterpBufferResult&) = delete;
};

template <InterpCallShape::Kind> struct InterpCallResult;
template <> struct InterpCallResult<InterpCallShape::IntKind>    { typedef InterpIntResult Type; };
template <> struct InterpCallResult<InterpCallShape::FloatKind>  { typedef InterpFloatResult Type; };
template <> struct InterpCallResult<InterpCallShape::BufferKind> { typedef InterpBufferResult Type; };

// Store the result of a call from v0 to v3. Several numbers are written in one piece, because they are often read in one
// piece afterwards, see InterpCallShape::FourBytes.
__attribute__((noinline, no_stack_protector)) static void StoreFloatResult(int8_t* result, InterpCallShape::Result kind, uint8x16_t v0, uint8x16_t v1, uint8x16_t v2, uint8x16_t v3)
{
    LIMITED_METHOD_CONTRACT;

    auto pair4   = [](uint8x16_t a, uint8x16_t b) { return vreinterpretq_u8_u32(vzip1q_u32(vreinterpretq_u32_u8(a), vreinterpretq_u32_u8(b))); };
    auto pair8   = [](uint8x16_t a, uint8x16_t b) { return vreinterpretq_u8_u64(vzip1q_u64(vreinterpretq_u64_u8(a), vreinterpretq_u64_u8(b))); };
    auto store4  = [=](int offset, uint8x16_t value) { vst1q_lane_u32((uint32_t*)(result + offset), vreinterpretq_u32_u8(value), 0); };
    auto store8  = [=](int offset, uint8x16_t value) { vst1q_lane_u64((uint64_t*)(result + offset), vreinterpretq_u64_u8(value), 0); };
    auto store16 = [=](int offset, uint8x16_t value) { vst1q_u8((uint8_t*)(result + offset), value); };

    switch (kind)
    {
        case InterpCallShape::Float:
            store4(0, v0);
            break;
        case InterpCallShape::Float2:
            store8(0, pair4(v0, v1));
            break;
        case InterpCallShape::Float3:
            store8(0, pair4(v0, v1));
            store4(8, v2);
            break;
        case InterpCallShape::Float4:
            store16(0, pair8(pair4(v0, v1), pair4(v2, v3)));
            break;
        case InterpCallShape::Double:
            store8(0, v0);
            break;
        case InterpCallShape::Double2:
            store16(0, pair8(v0, v1));
            break;
        case InterpCallShape::Double3:
            store16(0, pair8(v0, v1));
            store8(16, v2);
            break;
        case InterpCallShape::Double4:
            store16(0, pair8(v0, v1));
            store16(16, pair8(v2, v3));
            break;
        case InterpCallShape::Vector4:
            store16(48, v3);
            FALLTHROUGH;
        case InterpCallShape::Vector3:
            store16(32, v2);
            FALLTHROUGH;
        case InterpCallShape::Vector2:
            store16(16, v1);
            FALLTHROUGH;
        case InterpCallShape::Vector:
            store16(0, v0);
            break;
        default:
            UNREACHABLE();
    }
}

template <int index, typename Ints, typename Floats> struct InterpShapeCall;

template <int index, int... I, int... F>
struct InterpShapeCall<index, std::integer_sequence<int, I...>, std::integer_sequence<int, F...>>
{
    static constexpr InterpCallShape Shape = InterpCallShape::Decode(index);

    typedef typename InterpCallResult<Shape.kind>::Type Result;
    typedef Result (*Target)(InterpIndexed<I, int64_t>..., InterpIndexed<F, uint8x16_t>...);

    static FORCEINLINE int64_t LoadInt(const int8_t* stack, int32_t operand)
    {
        if (LIKELY((operand & InterpCallShape::OperandFlags) == 0))
        {
            return *(const int64_t*)(stack + operand);
        }
        if ((operand & InterpCallShape::FourBytes) != 0)
        {
            return *(const uint32_t*)(stack + operand - InterpCallShape::FourBytes);
        }
        return (int64_t)(stack + operand - InterpCallShape::Address);
    }

    static FORCEINLINE uint8x16_t LoadFloat(const int8_t* stack, int32_t operand)
    {
        if ((operand & InterpCallShape::FourBytes) != 0)
        {
            return vreinterpretq_u8_u32(vld1q_lane_u32((const uint32_t*)(stack + operand - InterpCallShape::FourBytes), vdupq_n_u32(0), 0));
        }
        if ((operand & InterpCallShape::SixteenBytes) != 0)
        {
            return vld1q_u8((const uint8_t*)(stack + operand - InterpCallShape::SixteenBytes));
        }
        return vreinterpretq_u8_u64(vld1q_lane_u64((const uint64_t*)(stack + operand), vdupq_n_u64(0), 0));
    }

    __attribute__((no_stack_protector)) static void Call(PCODE target, const int32_t* operands, int8_t* stack, int8_t* result)
    {
        const InterpCallShape::Result kind   = InterpCallShape::ResultOf(operands[0]);
        const int32_t*                ints   = operands + 1;
        const int32_t*                floats = ints + Shape.ints;
        if constexpr (Shape.kind == InterpCallShape::BufferKind)
        {
            new (result) Result(((Target)target)(LoadInt(stack, ints[I])..., LoadFloat(stack, floats[F])...));
        }
        else
        {
            const Result value = ((Target)target)(LoadInt(stack, ints[I])..., LoadFloat(stack, floats[F])...);
            if constexpr (Shape.kind == InterpCallShape::FloatKind)
            {
                StoreFloatResult(result, kind, value.values[0], value.values[1], value.values[2], value.values[3]);
            }
            else if (kind == InterpCallShape::Int)
            {
                memcpy(result, &value.first, sizeof(value.first));
            }
            else if (kind == InterpCallShape::IntInt)
            {
                memcpy(result, &value, sizeof(value));
            }
        }
    }
};

template <int index> static constexpr InterpShapeCaller GetShapeCaller()
{
    constexpr InterpCallShape shape = InterpCallShape::Decode(index);
    return InterpShapeCall<index, std::make_integer_sequence<int, shape.ints>, std::make_integer_sequence<int, shape.floats>>::Call;
}

#else // HOST_AMD64 && HOST_WINDOWS
#include <emmintrin.h>

template <InterpCallShape::Result> struct InterpCallResult  { typedef void Type; };
template <> struct InterpCallResult<InterpCallShape::Int>   { typedef int64_t Type; };
template <> struct InterpCallResult<InterpCallShape::Float> { typedef double Type; };

template <int index, typename Ints> struct InterpShapeCall;

template <int index, int... I>
struct InterpShapeCall<index, std::integer_sequence<int, I...>>
{
    static constexpr InterpCallShape Shape = InterpCallShape::Decode(index);
    static constexpr int             BufferIndex = (Shape.result == InterpCallShape::Buffer0) ? 0
                                                 : (Shape.result == InterpCallShape::Buffer1) ? 1 : -1;

    typedef typename InterpCallResult<Shape.result>::Type Result;
    typedef Result (*Target)(InterpIndexed<I, int64_t>...);
    // The compiler loads floating-point numbers for unknown parameters into both kinds of registers, because it doesn't
    // know which of them the callee reads. So these types also stand for integers.
    typedef Result (*TargetOfBoth)(...);

    static FORCEINLINE int64_t LoadInt(const int8_t* stack, const int32_t* operands, int8_t* result, int i)
    {
        if (i == BufferIndex)
        {
            return (int64_t)result;
        }
        const int32_t operand = operands[((BufferIndex >= 0) && (i > BufferIndex)) ? (i - 1) : i];
        if (LIKELY((operand & InterpCallShape::OperandFlags) == 0))
        {
            return *(const int64_t*)(stack + operand);
        }
        if ((operand & InterpCallShape::FourBytes) != 0)
        {
            return *(const uint32_t*)(stack + operand - InterpCallShape::FourBytes);
        }
        return (int64_t)(stack + operand - InterpCallShape::Address);
    }

    static FORCEINLINE double LoadBoth(const int8_t* stack, const int32_t* operands, int8_t* result, int i)
    {
        return _mm_cvtsd_f64(_mm_castsi128_pd(_mm_cvtsi64_si128(LoadInt(stack, operands, result, i))));
    }

    static FORCEINLINE Result CallTarget(PCODE target, const int32_t* operands, const int8_t* stack, int8_t* result)
    {
        if constexpr (Shape.inBoth)
        {
            return ((TargetOfBoth)target)(LoadBoth(stack, operands, result, I)...);
        }
        else
        {
            return ((Target)target)(LoadInt(stack, operands, result, I)...);
        }
    }

    static void Call(PCODE target, const int32_t* operands, int8_t* stack, int8_t* result)
    {
        operands++; // The first one is the number of the shape
        if constexpr (std::is_void_v<Result>)
        {
            CallTarget(target, operands, stack, result);
        }
        else
        {
            const Result value = CallTarget(target, operands, stack, result);
            memcpy(result, &value, sizeof(value));
        }
    }
};

template <int index> static constexpr InterpShapeCaller GetShapeCaller()
{
    constexpr InterpCallShape shape = InterpCallShape::Decode(index);
    return InterpShapeCall<index, std::make_integer_sequence<int, shape.ints + (shape.HasBuffer() ? 1 : 0)>>::Call;
}
#endif // HOST_AMD64 && HOST_UNIX

struct InterpShapeCallers
{
    InterpShapeCaller callers[InterpCallShape::NumShapes];
};

template <int... index> static constexpr InterpShapeCallers MakeShapeCallers(std::integer_sequence<int, index...>)
{
    return {{GetShapeCaller<index>()...}};
}

static constexpr InterpShapeCallers s_shapeCallers = MakeShapeCallers(std::make_integer_sequence<int, InterpCallShape::NumShapes>());

InterpShapeCaller GetInterpShapeCaller(int shape)
{
    LIMITED_METHOD_CONTRACT;
    return s_shapeCallers.callers[InterpCallShape::FunctionOf(shape)];
}

#endif // INTERP_CALL_SHAPES
