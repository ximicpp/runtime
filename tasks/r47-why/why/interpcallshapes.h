// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Shapes of the calls that INTOP_J_CALL_<n> makes, shared by the optimizing compiler and the executor.
//
// These instructions call a managed method that has machine code without a call stub. The shape says how many integer
// registers, floating-point registers and stack slots of the native calling convention the arguments take, and where
// the result is. The executor has a function for each shape. It is an ordinary C++ function that calls the method through
// a function pointer whose type has these parameters, so no code has to be generated.
//
// The calling conventions for Unix x64 and Arm64 assign the two kinds of registers independently of each other. The order
// of the integer and the floating-point arguments doesn't matter, and a callee ignores the registers that it doesn't
// expect. So a shape can also pass more registers than the method has.
//
// A number for the shape comes first in the operands of a call, then the frame offsets of the values for the integer
// registers, for the floating-point registers and for the stack.
#ifndef _INTERPCALLSHAPES_H_
#define _INTERPCALLSHAPES_H_

#include <stdint.h>

#if defined(HOST_AMD64) && defined(HOST_UNIX)
#define INTERP_CALL_SHAPES 1

struct InterpCallShape
{
    enum Result
    {
        Int,        // rax, or no result
        Float,      // xmm0
        IntInt,     // rax, rdx
        FloatFloat, // xmm0, xmm1
        IntFloat,   // rax, xmm0
        FloatInt,   // xmm0, rax
        Buffer0,    // The address of the result is the first argument
        Buffer1,    // It is the second one, after the this pointer
        Void,       // Leaves the slot for the result as it is. Only call stubs need this.
        NumResults
    };

    // The size of a unit of arguments on the stack
    static const int StackUnit = 16;

    // Set in the operand for a register if the value has only 4 bytes. To load 8 bytes that were just written as 4 takes
    // a processor many times as long, and what is behind the third number of a Vector3 is undefined.
    static const int FourBytes    = 1;
    static const int OperandFlags = FourBytes;

    static const int MaxInts   = 6;
    static const int MaxFloats = 8;

    // The same for the last unit on the stack, if at most 8 bytes of it belong to the argument
    static const int HalfUnit = 1;

    static const int NumIntLevels   = 6;
    static const int NumFloatLevels = 5;
    static const int NumStackLevels = 8;
    static const int NumShapes      = NumIntLevels * NumFloatLevels * NumStackLevels * NumResults;

    static constexpr int IntsOf(int level) { return (level < 4) ? level : level + 1; }     // 0, 1, 2, 3, 5, 6
    static constexpr int FloatsOf(int level) { return (level == 0) ? 0 : 1 << (level - 1); } // 0, 1, 2, 4, 8
    static constexpr int StacksOf(int level) // 0, 1, 2, and in pairs 2, 4, 6, 8, 12
    {
        return (level < 3) ? level : ((level == 7) ? 12 : 2 * (level - 2));
    }

    int  ints;       // integer registers, without the one for the buffer
    int  floats;     // floating-point registers
    int  stackUnits; // units of 16 bytes on the stack
    // Two units each are written at once with AVX. A callee that loads 32 bytes would have to wait for two separate writes.
    bool inPairs;
    Result result;

    constexpr bool HasBuffer() const { return (result == Buffer0) || (result == Buffer1); }
    constexpr int  NumOperands() const { return ints + floats + stackUnits; }
    constexpr int  OperandSize(int index, int32_t operand) const
    {
        return ((index < ints + floats) || ((operand & HalfUnit) != 0)) ? 8 : StackUnit;
    }

    // Rare combinations use the call stub
    constexpr bool IsSupported() const
    {
        return ((ints + (HasBuffer() ? 1 : 0)) <= 6) && ((result != Buffer1) || (ints > 0)) &&
               ((stackUnits == 0) ||
                ((floats <= 1) && (ints <= 3) && ((result == Int) || (result == Float) || HasBuffer())) ||
                // Vector3, Vector4 or Quaternion and Matrix4x4
                ((floats == 2) && (ints == 0) && ((result == FloatFloat) || (result == Buffer0))));
    }

    // The number of the function for this shape
    static constexpr int FunctionOf(int index) { return index; }

    static constexpr InterpCallShape Decode(int index)
    {
        InterpCallShape shape = {IntsOf(index / (NumResults * NumStackLevels * NumFloatLevels)),
                                 FloatsOf(index / (NumResults * NumStackLevels) % NumFloatLevels),
                                 StacksOf(index / NumResults % NumStackLevels),
                                 (index / NumResults % NumStackLevels) > 2, (Result)(index % NumResults)};
        return shape;
    }

    // Round the numbers up to a shape that exists, and get its index. Returns -1 if there is none.
    int Encode()
    {
        int intLevel = 0, floatLevel = 0, stackLevel = 0;
        while ((intLevel < NumIntLevels) && (IntsOf(intLevel) < ints))
        {
            intLevel++;
        }
        while ((floatLevel < NumFloatLevels) && (FloatsOf(floatLevel) < floats))
        {
            floatLevel++;
        }
        if (inPairs)
        {
            stackLevel = 3;
        }
        while ((stackLevel < NumStackLevels) && (StacksOf(stackLevel) < stackUnits))
        {
            stackLevel++;
        }
        if ((intLevel == NumIntLevels) || (floatLevel == NumFloatLevels) || (stackLevel == NumStackLevels))
        {
            return -1;
        }
        ints       = IntsOf(intLevel);
        floats     = FloatsOf(floatLevel);
        stackUnits = StacksOf(stackLevel);
        inPairs    = stackLevel > 2;
        if (!IsSupported())
        {
            return -1;
        }
        return ((intLevel * NumFloatLevels + floatLevel) * NumStackLevels + stackLevel) * NumResults + result;
    }
};

#elif defined(HOST_ARM64) && defined(HOST_UNIX)
#define INTERP_CALL_SHAPES 1

// All arguments are in registers. That is also why the differences between Apple's calling convention and the standard
// one don't matter here: between managed methods they are about arguments on the stack.
struct InterpCallShape
{
    enum Result
    {
        Void,   // Leaves the slot for the result as it is. Only call stubs need this.
        Int,    // x0, or no result
        IntInt, // x0, x1
        Buffer, // x8 is the address of the result
        // Up to 4 numbers or vectors, each in a register from v0 on
        Float,
        Float2,
        Float3,
        Float4,
        Double,
        Double2,
        Double3,
        Double4,
        Vector,
        Vector2,
        Vector3,
        Vector4,
        NumResults
    };

    // All results of a kind have the same function. So there are fewer functions, and the call itself doesn't depend on
    // the exact result.
    enum Kind
    {
        IntKind,
        BufferKind,
        FloatKind,
        NumKinds
    };

    // One of these bits can be set in an operand, whose offset is a multiple of 4.
    // The value has only 4 bytes. To load 8 bytes that were just written as 4 takes some processors many times as long.
    static const int FourBytes = 1;
    // For a floating-point register: the value has 16 bytes
    static const int SixteenBytes = 2;
    // For an integer register: the argument is the address of the slot. A struct of more than 16 bytes is passed like this.
    static const int Address      = 2;
    static const int OperandFlags = 3;

    static const int MaxInts   = 8;
    static const int MaxFloats = 8;

    static const int NumIntLevels   = 7;
    static const int NumFloatLevels = 5;
    static const int NumShapes      = NumIntLevels * NumFloatLevels * NumKinds;

    static constexpr int IntsOf(int level) { return (level < 5) ? level : 2 * level - 4; }     // 0, 1, 2, 3, 4, 6, 8
    static constexpr int FloatsOf(int level) { return (level == 0) ? 0 : 1 << (level - 1); } // 0, 1, 2, 4, 8

    int    ints;   // integer registers, without the one for the buffer
    int    floats; // floating-point registers
    Result result;
    Kind   kind;

    // FloatResult: The result for `count` numbers or vectors of 4, 8 or 16 bytes
    static constexpr Result FloatResult(int count, int size)
    {
        return (Result)(Float + ((size == 16) ? 8 : (size - 4)) + count - 1);
    }

    constexpr bool HasBuffer() const { return kind == BufferKind; }
    constexpr int  NumOperands() const { return ints + floats; }
    constexpr int  OperandSize(int index, int32_t operand) const
    {
        return ((index >= ints) && ((operand & SixteenBytes) != 0)) ? 16 : 8;
    }

    static constexpr int    FunctionOf(int number) { return number & 0xFF; }
    static constexpr Result ResultOf(int number) { return (Result)(number >> 8); }

    static constexpr InterpCallShape Decode(int number)
    {
        InterpCallShape shape = {IntsOf(FunctionOf(number) / (NumKinds * NumFloatLevels)),
                                 FloatsOf(FunctionOf(number) / NumKinds % NumFloatLevels), ResultOf(number),
                                 (Kind)(FunctionOf(number) % NumKinds)};
        return shape;
    }

    // Round the numbers up to a shape that exists, and get its number. Returns -1 if there is none.
    int Encode()
    {
        int intLevel = 0, floatLevel = 0;
        while ((intLevel < NumIntLevels) && (IntsOf(intLevel) < ints))
        {
            intLevel++;
        }
        while ((floatLevel < NumFloatLevels) && (FloatsOf(floatLevel) < floats))
        {
            floatLevel++;
        }
        if ((intLevel == NumIntLevels) || (floatLevel == NumFloatLevels))
        {
            return -1;
        }
        ints   = IntsOf(intLevel);
        floats = FloatsOf(floatLevel);
        kind   = (result == Buffer) ? BufferKind : ((result >= Float) ? FloatKind : IntKind);
        return ((intLevel * NumFloatLevels + floatLevel) * NumKinds + kind) | (result << 8);
    }
};
static_assert(InterpCallShape::NumShapes <= 0x100, "The number of a function needs more than 8 bits");

#elif defined(HOST_AMD64) && defined(HOST_WINDOWS)
#define INTERP_CALL_SHAPES 1

// Each argument takes one position, whatever its type: a register for the first four, then 8 bytes on the stack. Structs
// that don't have 1, 2, 4 or 8 bytes are passed by reference. So only the number of positions matters, and a call can also
// pass more than the method has.
struct InterpCallShape
{
    enum Result
    {
        Void,    // Leaves the slot for the result as it is. Only call stubs need this.
        Int,     // rax, or no result
        Float,   // xmm0
        Buffer0, // The address of the result is the first argument
        Buffer1, // It is the second one, after the this pointer
        NumResults
    };

    // One of these bits can be set in an operand, whose offset is a multiple of 4.
    // The value has only 4 bytes. To load 8 bytes that were just written as 4 takes a processor many times as long.
    static const int FourBytes = 1;
    // The argument is the address of the slot
    static const int Address      = 2;
    static const int OperandFlags = 3;

    static const int MaxInts   = 8;
    static const int MaxFloats = 8;

    static const int NumLevels = 7;
    static const int NumShapes = NumLevels * 2 * NumResults;

    static constexpr int IntsOf(int level) { return (level < 5) ? level : 2 * level - 4; } // 0, 1, 2, 3, 4, 6, 8

    int    ints;   // arguments, without the one for the buffer
    int    floats; // how many of them are floating-point numbers, for Encode. 0 in a shape that exists.
    bool   inBoth; // The values are loaded into both kinds of registers, because at least one is a floating-point number
    Result result;

    constexpr bool HasBuffer() const { return (result == Buffer0) || (result == Buffer1); }
    constexpr int  NumOperands() const { return ints; }
    constexpr int  OperandSize(int, int32_t) const { return 8; }

    // The number of the function for this shape
    static constexpr int FunctionOf(int index) { return index; }

    static constexpr InterpCallShape Decode(int index)
    {
        InterpCallShape shape = {IntsOf(index / (NumResults * 2)), 0, (index / NumResults % 2) != 0,
                                 (Result)(index % NumResults)};
        return shape;
    }

    // Round the number up to a shape that exists, and get its index. Returns -1 if there is none.
    int Encode()
    {
        int level = 0;
        while ((level < NumLevels) && (IntsOf(level) < ints))
        {
            level++;
        }
        if ((level == NumLevels) || ((result == Buffer1) && (ints == 0)))
        {
            return -1;
        }
        ints   = IntsOf(level);
        inBoth = floats != 0;
        floats = 0;
        return (level * 2 + (inBoth ? 1 : 0)) * NumResults + result;
    }
};
#endif // HOST_AMD64 && HOST_WINDOWS

#endif // _INTERPCALLSHAPES_H_
