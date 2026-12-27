// The thread variable of the runtime for the small program on macOS, if the C++ one isn't found by the helpers
.section __DATA,__thread_bss,thread_local_zerofill
.p2align 4
_t_runtime_thread_locals$tlv$init: .zero 4096
.section __DATA,__thread_vars,thread_local_variables
.globl _t_runtime_thread_locals
_t_runtime_thread_locals:
    .quad __tlv_bootstrap
    .quad 0
    .quad _t_runtime_thread_locals$tlv$init
.subsections_via_symbols
