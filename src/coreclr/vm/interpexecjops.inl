// Generated: handlers of the opcodes emitted only by the optimizing interpreter compiler.
                INTOP_CASE(INTOP_J_ENTRY)
                {
                    int64_t* zero = LOCAL_VAR_ADDR(ip[1], int64_t);
                    for (int32_t n = ip[2]; n > 0; n--) *zero++ = 0;
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BR_POLL)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += ip[1];
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BEQ_I4_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], int32_t) == (int32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLEQ_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int32_t) == LOCAL_VAR(ip[2], int32_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLEQ_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int32_t) == (int32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CEQ_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) == (int32_t)(int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BNE_I4_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], int32_t) != (int32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLNE_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int32_t) != LOCAL_VAR(ip[2], int32_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLNE_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int32_t) != (int32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ADDBLNE_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    int32_t v = LOCAL_VAR(ip[1], int32_t) + ip[2];
                    LOCAL_VAR(ip[1], int32_t) = v;
                    ip += (v != LOCAL_VAR(ip[3], int32_t)) ? ip[4] : 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ADDBLNE_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    int32_t v = LOCAL_VAR(ip[1], int32_t) + ip[2];
                    LOCAL_VAR(ip[1], int32_t) = v;
                    ip += (v != ip[3]) ? ip[4] : 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CNE_I4)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) != LOCAL_VAR(ip[3], int32_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CNE_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) != (int32_t)(int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLT_I4_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], int32_t) < (int32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLT_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int32_t) < LOCAL_VAR(ip[2], int32_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLT_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int32_t) < (int32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ADDBLLT_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    int32_t v = LOCAL_VAR(ip[1], int32_t) + ip[2];
                    LOCAL_VAR(ip[1], int32_t) = v;
                    ip += (v < LOCAL_VAR(ip[3], int32_t)) ? ip[4] : 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ADDBLLT_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    int32_t v = LOCAL_VAR(ip[1], int32_t) + ip[2];
                    LOCAL_VAR(ip[1], int32_t) = v;
                    ip += (v < ip[3]) ? ip[4] : 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CLT_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) < (int32_t)(int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLE_I4_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], int32_t) <= (int32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLE_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int32_t) <= LOCAL_VAR(ip[2], int32_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLE_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int32_t) <= (int32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ADDBLLE_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    int32_t v = LOCAL_VAR(ip[1], int32_t) + ip[2];
                    LOCAL_VAR(ip[1], int32_t) = v;
                    ip += (v <= LOCAL_VAR(ip[3], int32_t)) ? ip[4] : 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ADDBLLE_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    int32_t v = LOCAL_VAR(ip[1], int32_t) + ip[2];
                    LOCAL_VAR(ip[1], int32_t) = v;
                    ip += (v <= ip[3]) ? ip[4] : 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CLE_I4)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) <= LOCAL_VAR(ip[3], int32_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CLE_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) <= (int32_t)(int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BGT_I4_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], int32_t) > (int32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGT_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int32_t) > LOCAL_VAR(ip[2], int32_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGT_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int32_t) > (int32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ADDBLGT_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    int32_t v = LOCAL_VAR(ip[1], int32_t) + ip[2];
                    LOCAL_VAR(ip[1], int32_t) = v;
                    ip += (v > LOCAL_VAR(ip[3], int32_t)) ? ip[4] : 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ADDBLGT_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    int32_t v = LOCAL_VAR(ip[1], int32_t) + ip[2];
                    LOCAL_VAR(ip[1], int32_t) = v;
                    ip += (v > ip[3]) ? ip[4] : 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CGT_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) > (int32_t)(int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BGE_I4_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], int32_t) >= (int32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGE_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int32_t) >= LOCAL_VAR(ip[2], int32_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGE_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int32_t) >= (int32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ADDBLGE_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    int32_t v = LOCAL_VAR(ip[1], int32_t) + ip[2];
                    LOCAL_VAR(ip[1], int32_t) = v;
                    ip += (v >= LOCAL_VAR(ip[3], int32_t)) ? ip[4] : 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ADDBLGE_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    int32_t v = LOCAL_VAR(ip[1], int32_t) + ip[2];
                    LOCAL_VAR(ip[1], int32_t) = v;
                    ip += (v >= ip[3]) ? ip[4] : 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CGE_I4)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) >= LOCAL_VAR(ip[3], int32_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CGE_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) >= (int32_t)(int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLT_UN_I4_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], uint32_t) < (uint32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLT_UN_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint32_t) < LOCAL_VAR(ip[2], uint32_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLT_UN_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint32_t) < (uint32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CLT_UN_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], uint32_t) < (uint32_t)(int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLE_UN_I4_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], uint32_t) <= (uint32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLE_UN_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint32_t) <= LOCAL_VAR(ip[2], uint32_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLE_UN_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint32_t) <= (uint32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CLE_UN_I4)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], uint32_t) <= LOCAL_VAR(ip[3], uint32_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CLE_UN_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], uint32_t) <= (uint32_t)(int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BGT_UN_I4_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], uint32_t) > (uint32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGT_UN_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint32_t) > LOCAL_VAR(ip[2], uint32_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGT_UN_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint32_t) > (uint32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CGT_UN_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], uint32_t) > (uint32_t)(int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BGE_UN_I4_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], uint32_t) >= (uint32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGE_UN_I4)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint32_t) >= LOCAL_VAR(ip[2], uint32_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGE_UN_I4_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint32_t) >= (uint32_t)(int32_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CGE_UN_I4)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], uint32_t) >= LOCAL_VAR(ip[3], uint32_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CGE_UN_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], uint32_t) >= (uint32_t)(int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BEQ_I8_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], int64_t) == (int64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLEQ_I8)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int64_t) == LOCAL_VAR(ip[2], int64_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLEQ_I8_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int64_t) == (int64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CEQ_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int64_t) == (int64_t)(int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BNE_I8_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], int64_t) != (int64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLNE_I8)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int64_t) != LOCAL_VAR(ip[2], int64_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLNE_I8_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int64_t) != (int64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CNE_I8)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int64_t) != LOCAL_VAR(ip[3], int64_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CNE_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int64_t) != (int64_t)(int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLT_I8_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], int64_t) < (int64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLT_I8)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int64_t) < LOCAL_VAR(ip[2], int64_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLT_I8_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int64_t) < (int64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CLT_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int64_t) < (int64_t)(int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLE_I8_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], int64_t) <= (int64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLE_I8)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int64_t) <= LOCAL_VAR(ip[2], int64_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLE_I8_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int64_t) <= (int64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CLE_I8)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int64_t) <= LOCAL_VAR(ip[3], int64_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CLE_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int64_t) <= (int64_t)(int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BGT_I8_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], int64_t) > (int64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGT_I8)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int64_t) > LOCAL_VAR(ip[2], int64_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGT_I8_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int64_t) > (int64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CGT_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int64_t) > (int64_t)(int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BGE_I8_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], int64_t) >= (int64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGE_I8)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int64_t) >= LOCAL_VAR(ip[2], int64_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGE_I8_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], int64_t) >= (int64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CGE_I8)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int64_t) >= LOCAL_VAR(ip[3], int64_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CGE_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int64_t) >= (int64_t)(int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLT_UN_I8_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], uint64_t) < (uint64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLT_UN_I8)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint64_t) < LOCAL_VAR(ip[2], uint64_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLT_UN_I8_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint64_t) < (uint64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CLT_UN_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], uint64_t) < (uint64_t)(int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLE_UN_I8_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], uint64_t) <= (uint64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLE_UN_I8)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint64_t) <= LOCAL_VAR(ip[2], uint64_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLLE_UN_I8_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint64_t) <= (uint64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CLE_UN_I8)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], uint64_t) <= LOCAL_VAR(ip[3], uint64_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CLE_UN_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], uint64_t) <= (uint64_t)(int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BGT_UN_I8_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], uint64_t) > (uint64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGT_UN_I8)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint64_t) > LOCAL_VAR(ip[2], uint64_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGT_UN_I8_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint64_t) > (uint64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CGT_UN_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], uint64_t) > (uint64_t)(int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BGE_UN_I8_IMM)
                {
                    ip += (LOCAL_VAR(ip[1], uint64_t) >= (uint64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGE_UN_I8)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint64_t) >= LOCAL_VAR(ip[2], uint64_t)) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BLGE_UN_I8_IMM)
                {
                    if (UNLIKELY(g_TrapReturningThreads)) { pFrame->ip = ip; InterpHandleThreadTrap(); }
                    ip += (LOCAL_VAR(ip[1], uint64_t) >= (uint64_t)(int64_t)ip[2]) ? ip[3] : 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CGE_UN_I8)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], uint64_t) >= LOCAL_VAR(ip[3], uint64_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CGE_UN_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], uint64_t) >= (uint64_t)(int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MUL_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = (int32_t)(LOCAL_VAR(ip[2], uint32_t) * (uint32_t)(int32_t)ip[3]);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_AND_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) & (int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_OR_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) | (int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_XOR_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) ^ (int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_SHL_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = (int32_t)(LOCAL_VAR(ip[2], uint32_t) << (ip[3] & 31));
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_SHR_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) >> (ip[3] & 31);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_SHR_UN_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = (int32_t)(LOCAL_VAR(ip[2], uint32_t) >> (ip[3] & 31));
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_RSUB_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = (int32_t)((uint32_t)(int32_t)ip[3] - LOCAL_VAR(ip[2], uint32_t));
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_DIV_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) / (int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_REM_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) % (int32_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_DIV_UN_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = (int32_t)(LOCAL_VAR(ip[2], uint32_t) / (uint32_t)(int32_t)ip[3]);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_REM_UN_I4_IMM)
                {
                    LOCAL_VAR(ip[1], int32_t) = (int32_t)(LOCAL_VAR(ip[2], uint32_t) % (uint32_t)(int32_t)ip[3]);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MULADD_I4)
                {
                    LOCAL_VAR(ip[1], int32_t) = (int32_t)(LOCAL_VAR(ip[2], uint32_t) * LOCAL_VAR(ip[3], uint32_t) + LOCAL_VAR(ip[4], uint32_t));
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ROL_I4)
                {
                    uint32_t v = LOCAL_VAR(ip[2], uint32_t); uint32_t n = LOCAL_VAR(ip[3], uint32_t) & 31;
                    LOCAL_VAR(ip[1], uint32_t) = n ? (v << n) | (v >> (32 - n)) : v;
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ROR_I4)
                {
                    uint32_t v = LOCAL_VAR(ip[2], uint32_t); uint32_t n = LOCAL_VAR(ip[3], uint32_t) & 31;
                    LOCAL_VAR(ip[1], uint32_t) = n ? (v >> n) | (v << (32 - n)) : v;
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_SELECT_I4)
                {
                    LOCAL_VAR(ip[1], int32_t) = LOCAL_VAR(ip[2], int32_t) ? LOCAL_VAR(ip[3], int32_t) : LOCAL_VAR(ip[4], int32_t);
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ABS_I4)
                {
                    int32_t v = LOCAL_VAR(ip[2], int32_t); LOCAL_VAR(ip[1], int32_t) = v < 0 ? (int32_t)(0 - (uint32_t)v) : v;
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MUL_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int64_t) = (int64_t)(LOCAL_VAR(ip[2], uint64_t) * (uint64_t)(int64_t)ip[3]);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_AND_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int64_t) = LOCAL_VAR(ip[2], int64_t) & (int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_OR_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int64_t) = LOCAL_VAR(ip[2], int64_t) | (int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_XOR_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int64_t) = LOCAL_VAR(ip[2], int64_t) ^ (int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_SHL_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int64_t) = (int64_t)(LOCAL_VAR(ip[2], uint64_t) << (ip[3] & 63));
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_SHR_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int64_t) = LOCAL_VAR(ip[2], int64_t) >> (ip[3] & 63);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_SHR_UN_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int64_t) = (int64_t)(LOCAL_VAR(ip[2], uint64_t) >> (ip[3] & 63));
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_RSUB_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int64_t) = (int64_t)((uint64_t)(int64_t)ip[3] - LOCAL_VAR(ip[2], uint64_t));
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_DIV_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int64_t) = LOCAL_VAR(ip[2], int64_t) / (int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_REM_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int64_t) = LOCAL_VAR(ip[2], int64_t) % (int64_t)ip[3];
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_DIV_UN_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int64_t) = (int64_t)(LOCAL_VAR(ip[2], uint64_t) / (uint64_t)(int64_t)ip[3]);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_REM_UN_I8_IMM)
                {
                    LOCAL_VAR(ip[1], int64_t) = (int64_t)(LOCAL_VAR(ip[2], uint64_t) % (uint64_t)(int64_t)ip[3]);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MULADD_I8)
                {
                    LOCAL_VAR(ip[1], int64_t) = (int64_t)(LOCAL_VAR(ip[2], uint64_t) * LOCAL_VAR(ip[3], uint64_t) + LOCAL_VAR(ip[4], uint64_t));
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ROL_I8)
                {
                    uint64_t v = LOCAL_VAR(ip[2], uint64_t); uint32_t n = LOCAL_VAR(ip[3], uint32_t) & 63;
                    LOCAL_VAR(ip[1], uint64_t) = n ? (v << n) | (v >> (64 - n)) : v;
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ROR_I8)
                {
                    uint64_t v = LOCAL_VAR(ip[2], uint64_t); uint32_t n = LOCAL_VAR(ip[3], uint32_t) & 63;
                    LOCAL_VAR(ip[1], uint64_t) = n ? (v >> n) | (v << (64 - n)) : v;
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_SELECT_I8)
                {
                    LOCAL_VAR(ip[1], int64_t) = LOCAL_VAR(ip[2], int32_t) ? LOCAL_VAR(ip[3], int64_t) : LOCAL_VAR(ip[4], int64_t);
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ABS_I8)
                {
                    int64_t v = LOCAL_VAR(ip[2], int64_t); LOCAL_VAR(ip[1], int64_t) = v < 0 ? (int64_t)(0 - (uint64_t)v) : v;
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MULADD_R4)
                {
                    float m = LOCAL_VAR(ip[2], float) * LOCAL_VAR(ip[3], float);
                    LOCAL_VAR(ip[1], float) = m + LOCAL_VAR(ip[4], float);
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MULSUB_R4)
                {
                    float m = LOCAL_VAR(ip[2], float) * LOCAL_VAR(ip[3], float);
                    LOCAL_VAR(ip[1], float) = m - LOCAL_VAR(ip[4], float);
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MULRSUB_R4)
                {
                    float m = LOCAL_VAR(ip[2], float) * LOCAL_VAR(ip[3], float);
                    LOCAL_VAR(ip[1], float) = LOCAL_VAR(ip[4], float) - m;
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ABS_R4)
                {
                    LOCAL_VAR(ip[1], float) = fabsf(LOCAL_VAR(ip[2], float));
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CEIL_R4)
                {
                    LOCAL_VAR(ip[1], float) = ceilf(LOCAL_VAR(ip[2], float));
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_FLOOR_R4)
                {
                    LOCAL_VAR(ip[1], float) = floorf(LOCAL_VAR(ip[2], float));
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_TRUNC_R4)
                {
                    LOCAL_VAR(ip[1], float) = truncf(LOCAL_VAR(ip[2], float));
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MAX_R4) // IEEE maximum, minimum: propagates NaN, -0 is smaller than +0
                {
                    float a = LOCAL_VAR(ip[2], float), b = LOCAL_VAR(ip[3], float);
                    LOCAL_VAR(ip[1], float) = ((a != a) || (a > b) || ((a == b) && !signbit(a))) ? a : b;
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MIN_R4) // IEEE maximum, minimum: propagates NaN, -0 is smaller than +0
                {
                    float a = LOCAL_VAR(ip[2], float), b = LOCAL_VAR(ip[3], float);
                    LOCAL_VAR(ip[1], float) = ((a != a) || (a < b) || ((a == b) && signbit(a))) ? a : b;
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ROUND_R4)
                {
                    LOCAL_VAR(ip[1], float) = rintf(LOCAL_VAR(ip[2], float));
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MULADD_R8)
                {
                    double m = LOCAL_VAR(ip[2], double) * LOCAL_VAR(ip[3], double);
                    LOCAL_VAR(ip[1], double) = m + LOCAL_VAR(ip[4], double);
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MULSUB_R8)
                {
                    double m = LOCAL_VAR(ip[2], double) * LOCAL_VAR(ip[3], double);
                    LOCAL_VAR(ip[1], double) = m - LOCAL_VAR(ip[4], double);
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MULRSUB_R8)
                {
                    double m = LOCAL_VAR(ip[2], double) * LOCAL_VAR(ip[3], double);
                    LOCAL_VAR(ip[1], double) = LOCAL_VAR(ip[4], double) - m;
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ABS_R8)
                {
                    LOCAL_VAR(ip[1], double) = fabs(LOCAL_VAR(ip[2], double));
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CEIL_R8)
                {
                    LOCAL_VAR(ip[1], double) = ceil(LOCAL_VAR(ip[2], double));
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_FLOOR_R8)
                {
                    LOCAL_VAR(ip[1], double) = floor(LOCAL_VAR(ip[2], double));
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_TRUNC_R8)
                {
                    LOCAL_VAR(ip[1], double) = trunc(LOCAL_VAR(ip[2], double));
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MAX_R8) // IEEE maximum, minimum: propagates NaN, -0 is smaller than +0
                {
                    double a = LOCAL_VAR(ip[2], double), b = LOCAL_VAR(ip[3], double);
                    LOCAL_VAR(ip[1], double) = ((a != a) || (a > b) || ((a == b) && !signbit(a))) ? a : b;
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MIN_R8) // IEEE maximum, minimum: propagates NaN, -0 is smaller than +0
                {
                    double a = LOCAL_VAR(ip[2], double), b = LOCAL_VAR(ip[3], double);
                    LOCAL_VAR(ip[1], double) = ((a != a) || (a < b) || ((a == b) && signbit(a))) ? a : b;
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_ROUND_R8)
                {
                    LOCAL_VAR(ip[1], double) = rint(LOCAL_VAR(ip[2], double));
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDX_I1)
                {
                    char* addr = LOCAL_VAR(ip[2], char*) + (size_t)LOCAL_VAR(ip[3], uint32_t) * sizeof(int8_t) + ip[4];
                    NULL_CHECK_SMALL(addr);
                    LOCAL_VAR(ip[1], int32_t) = *(int8_t*)addr;
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDABS_I1)
                {
                    LOCAL_VAR(ip[1], int32_t) = *(int8_t*)(((uint64_t)(uint32_t)ip[2]) | ((uint64_t)(uint32_t)ip[3] << 32));
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDX_U1)
                {
                    char* addr = LOCAL_VAR(ip[2], char*) + (size_t)LOCAL_VAR(ip[3], uint32_t) * sizeof(uint8_t) + ip[4];
                    NULL_CHECK_SMALL(addr);
                    LOCAL_VAR(ip[1], int32_t) = *(uint8_t*)addr;
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDABS_U1)
                {
                    LOCAL_VAR(ip[1], int32_t) = *(uint8_t*)(((uint64_t)(uint32_t)ip[2]) | ((uint64_t)(uint32_t)ip[3] << 32));
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDX_I2)
                {
                    char* addr = LOCAL_VAR(ip[2], char*) + (size_t)LOCAL_VAR(ip[3], uint32_t) * sizeof(int16_t) + ip[4];
                    NULL_CHECK_SMALL(addr);
                    LOCAL_VAR(ip[1], int32_t) = *(int16_t*)addr;
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDABS_I2)
                {
                    LOCAL_VAR(ip[1], int32_t) = *(int16_t*)(((uint64_t)(uint32_t)ip[2]) | ((uint64_t)(uint32_t)ip[3] << 32));
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDX_U2)
                {
                    char* addr = LOCAL_VAR(ip[2], char*) + (size_t)LOCAL_VAR(ip[3], uint32_t) * sizeof(uint16_t) + ip[4];
                    NULL_CHECK_SMALL(addr);
                    LOCAL_VAR(ip[1], int32_t) = *(uint16_t*)addr;
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDABS_U2)
                {
                    LOCAL_VAR(ip[1], int32_t) = *(uint16_t*)(((uint64_t)(uint32_t)ip[2]) | ((uint64_t)(uint32_t)ip[3] << 32));
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDX_4)
                {
                    char* addr = LOCAL_VAR(ip[2], char*) + (size_t)LOCAL_VAR(ip[3], uint32_t) * sizeof(int32_t) + ip[4];
                    NULL_CHECK_SMALL(addr);
                    LOCAL_VAR(ip[1], int32_t) = *(int32_t*)addr;
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDABS_4)
                {
                    LOCAL_VAR(ip[1], int32_t) = *(int32_t*)(((uint64_t)(uint32_t)ip[2]) | ((uint64_t)(uint32_t)ip[3] << 32));
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDX_8)
                {
                    char* addr = LOCAL_VAR(ip[2], char*) + (size_t)LOCAL_VAR(ip[3], uint32_t) * sizeof(int64_t) + ip[4];
                    NULL_CHECK_SMALL(addr);
                    LOCAL_VAR(ip[1], int64_t) = *(int64_t*)addr;
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDABS_8)
                {
                    LOCAL_VAR(ip[1], int64_t) = *(int64_t*)(((uint64_t)(uint32_t)ip[2]) | ((uint64_t)(uint32_t)ip[3] << 32));
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STX_1)
                {
                    char* addr = LOCAL_VAR(ip[1], char*) + (size_t)LOCAL_VAR(ip[2], uint32_t) * sizeof(int8_t) + ip[4];
                    NULL_CHECK_SMALL(addr);
                    *(int8_t*)addr = (int8_t)LOCAL_VAR(ip[3], int32_t);
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STABS_1)
                {
                    *(int8_t*)(((uint64_t)(uint32_t)ip[2]) | ((uint64_t)(uint32_t)ip[3] << 32)) = (int8_t)LOCAL_VAR(ip[1], int32_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STX_2)
                {
                    char* addr = LOCAL_VAR(ip[1], char*) + (size_t)LOCAL_VAR(ip[2], uint32_t) * sizeof(int16_t) + ip[4];
                    NULL_CHECK_SMALL(addr);
                    *(int16_t*)addr = (int16_t)LOCAL_VAR(ip[3], int32_t);
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STABS_2)
                {
                    *(int16_t*)(((uint64_t)(uint32_t)ip[2]) | ((uint64_t)(uint32_t)ip[3] << 32)) = (int16_t)LOCAL_VAR(ip[1], int32_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STX_4)
                {
                    char* addr = LOCAL_VAR(ip[1], char*) + (size_t)LOCAL_VAR(ip[2], uint32_t) * sizeof(int32_t) + ip[4];
                    NULL_CHECK_SMALL(addr);
                    *(int32_t*)addr = (int32_t)LOCAL_VAR(ip[3], int32_t);
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STABS_4)
                {
                    *(int32_t*)(((uint64_t)(uint32_t)ip[2]) | ((uint64_t)(uint32_t)ip[3] << 32)) = (int32_t)LOCAL_VAR(ip[1], int32_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STX_8)
                {
                    char* addr = LOCAL_VAR(ip[1], char*) + (size_t)LOCAL_VAR(ip[2], uint32_t) * sizeof(int64_t) + ip[4];
                    NULL_CHECK_SMALL(addr);
                    *(int64_t*)addr = (int64_t)LOCAL_VAR(ip[3], int64_t);
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STABS_8)
                {
                    *(int64_t*)(((uint64_t)(uint32_t)ip[2]) | ((uint64_t)(uint32_t)ip[3] << 32)) = (int64_t)LOCAL_VAR(ip[1], int64_t);
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STX_REF)
                {
                    char* addr = LOCAL_VAR(ip[1], char*) + (size_t)LOCAL_VAR(ip[2], uint32_t) * sizeof(void*) + ip[4];
                    NULL_CHECK_SMALL(addr);
                    OBJECTREF storeObj = LOCAL_VAR_OBJREF(ip[3]);
                    SetObjectReferenceUnchecked((OBJECTREF*)addr, storeObj);
                    ip += 5;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LEAX)
                {
                    LOCAL_VAR(ip[1], char*) = LOCAL_VAR(ip[2], char*) + (size_t)LOCAL_VAR(ip[3], uint32_t) * (size_t)ip[4] + ip[5];
                    ip += 6;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LEAX8)
                {
                    LOCAL_VAR(ip[1], char*) = LOCAL_VAR(ip[2], char*) + LOCAL_VAR(ip[3], int64_t) * (int64_t)ip[4] + ip[5];
                    ip += 6;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BOUNDS)
                {
                    if (UNLIKELY(LOCAL_VAR(ip[1], uint32_t) >= LOCAL_VAR(ip[2], uint32_t))) INTERP_THROW(kIndexOutOfRangeException);
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_BOUNDS_ARR)
                {
                    ArrayBase* arr = LOCAL_VAR(ip[2], ArrayBase*);
                    NULL_CHECK(arr);
                    if (UNLIKELY(LOCAL_VAR(ip[1], uint32_t) >= arr->GetNumComponents())) INTERP_THROW(kIndexOutOfRangeException);
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MOV_12)
                {
                    int64_t a = LOCAL_VAR(ip[2], int64_t); int32_t b = LOCAL_VAR(ip[2] + 8, int32_t);
                    LOCAL_VAR(ip[1], int64_t) = a; LOCAL_VAR(ip[1] + 8, int32_t) = b;
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MOV_16)
                {
                    int64_t* s = LOCAL_VAR_ADDR(ip[2], int64_t); int64_t* d = LOCAL_VAR_ADDR(ip[1], int64_t);
                    int64_t t0 = s[0]; int64_t t1 = s[1];
                    d[0] = t0; d[1] = t1;
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MOV_24)
                {
                    int64_t* s = LOCAL_VAR_ADDR(ip[2], int64_t); int64_t* d = LOCAL_VAR_ADDR(ip[1], int64_t);
                    int64_t t0 = s[0]; int64_t t1 = s[1]; int64_t t2 = s[2];
                    d[0] = t0; d[1] = t1; d[2] = t2;
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_MOV_32)
                {
                    int64_t* s = LOCAL_VAR_ADDR(ip[2], int64_t); int64_t* d = LOCAL_VAR_ADDR(ip[1], int64_t);
                    int64_t t0 = s[0]; int64_t t1 = s[1]; int64_t t2 = s[2]; int64_t t3 = s[3];
                    d[0] = t0; d[1] = t1; d[2] = t2; d[3] = t3;
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STLOC_1)
                {
                    LOCAL_VAR(ip[1], int8_t) = (int8_t)LOCAL_VAR(ip[2], int32_t);
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STLOC_2)
                {
                    LOCAL_VAR(ip[1], int16_t) = (int16_t)LOCAL_VAR(ip[2], int32_t);
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDIND_12)
                {
                    char* src = LOCAL_VAR(ip[2], char*);
                    NULL_CHECK_SMALL(src);
                    int64_t a = *(int64_t*)(src + ip[3]); int32_t b = *(int32_t*)(src + ip[3] + 8);
                    LOCAL_VAR(ip[1], int64_t) = a; LOCAL_VAR(ip[1] + 8, int32_t) = b;
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STIND_12)
                {
                    char* dst = LOCAL_VAR(ip[1], char*);
                    NULL_CHECK_SMALL(dst);
                    int64_t a = LOCAL_VAR(ip[2], int64_t); int32_t b = LOCAL_VAR(ip[2] + 8, int32_t);
                    *(int64_t*)(dst + ip[3]) = a; *(int32_t*)(dst + ip[3] + 8) = b;
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LDIND_16)
                {
                    char* src = LOCAL_VAR(ip[2], char*);
                    NULL_CHECK_SMALL(src);
                    int64_t a = *(int64_t*)(src + ip[3]); int64_t b = *(int64_t*)(src + ip[3] + 8);
                    LOCAL_VAR(ip[1], int64_t) = a; LOCAL_VAR(ip[1] + 8, int64_t) = b;
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_STIND_16)
                {
                    char* dst = LOCAL_VAR(ip[1], char*);
                    NULL_CHECK_SMALL(dst);
                    int64_t a = LOCAL_VAR(ip[2], int64_t); int64_t b = LOCAL_VAR(ip[2] + 8, int64_t);
                    *(int64_t*)(dst + ip[3]) = a; *(int64_t*)(dst + ip[3] + 8) = b;
                    ip += 4;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CPOBJ)
                {
                    char* dst = LOCAL_VAR(ip[1], char*); char* src = LOCAL_VAR(ip[2], char*);
                    NULL_CHECK_SMALL(dst); NULL_CHECK_SMALL(src);
                    CopyValueClassUnchecked(dst + ip[3], src + ip[4], (MethodTable*)pMethod->pDataItems[ip[5]]);
                    ip += 6;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_CPBLK_IMM)
                {
                    char* dst = LOCAL_VAR(ip[1], char*); char* src = LOCAL_VAR(ip[2], char*);
                    NULL_CHECK_SMALL(dst); NULL_CHECK_SMALL(src);
                    memmove(dst + ip[3], src + ip[4], (size_t)ip[5]);
                    ip += 6;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_NULLCHECK)
                {
                    NULL_CHECK_SMALL(LOCAL_VAR(ip[1], char*));
                    ip += 2;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_HELPER_0)
                {
                    typedef int64_t (*FN)();
                    FN fn = GetPossiblyIndirectHelper<FN>(pMethod, ip[2]);
                    const int32_t* a = ip;
                    ip += 3;
                    pFrame->ip = ip;
                    int64_t r = fn();
                    LOCAL_VAR(a[1], int64_t) = r;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_HELPER_1)
                {
                    typedef int64_t (*FN)(int64_t);
                    FN fn = GetPossiblyIndirectHelper<FN>(pMethod, ip[2]);
                    const int32_t* a = ip;
                    ip += 4;
                    pFrame->ip = ip;
                    int64_t r = fn(LOCAL_VAR(a[3], int64_t));
                    LOCAL_VAR(a[1], int64_t) = r;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_HELPER_2)
                {
                    typedef int64_t (*FN)(int64_t, int64_t);
                    FN fn = GetPossiblyIndirectHelper<FN>(pMethod, ip[2]);
                    const int32_t* a = ip;
                    ip += 5;
                    pFrame->ip = ip;
                    int64_t r = fn(LOCAL_VAR(a[3], int64_t), LOCAL_VAR(a[4], int64_t));
                    LOCAL_VAR(a[1], int64_t) = r;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_HELPER_3)
                {
                    typedef int64_t (*FN)(int64_t, int64_t, int64_t);
                    FN fn = GetPossiblyIndirectHelper<FN>(pMethod, ip[2]);
                    const int32_t* a = ip;
                    ip += 6;
                    pFrame->ip = ip;
                    int64_t r = fn(LOCAL_VAR(a[3], int64_t), LOCAL_VAR(a[4], int64_t), LOCAL_VAR(a[5], int64_t));
                    LOCAL_VAR(a[1], int64_t) = r;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_HELPER_4)
                {
                    typedef int64_t (*FN)(int64_t, int64_t, int64_t, int64_t);
                    FN fn = GetPossiblyIndirectHelper<FN>(pMethod, ip[2]);
                    const int32_t* a = ip;
                    ip += 7;
                    pFrame->ip = ip;
                    int64_t r = fn(LOCAL_VAR(a[3], int64_t), LOCAL_VAR(a[4], int64_t), LOCAL_VAR(a[5], int64_t), LOCAL_VAR(a[6], int64_t));
                    LOCAL_VAR(a[1], int64_t) = r;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_HELPER_5)
                {
                    typedef int64_t (*FN)(int64_t, int64_t, int64_t, int64_t, int64_t);
                    FN fn = GetPossiblyIndirectHelper<FN>(pMethod, ip[2]);
                    const int32_t* a = ip;
                    ip += 8;
                    pFrame->ip = ip;
                    int64_t r = fn(LOCAL_VAR(a[3], int64_t), LOCAL_VAR(a[4], int64_t), LOCAL_VAR(a[5], int64_t), LOCAL_VAR(a[6], int64_t), LOCAL_VAR(a[7], int64_t));
                    LOCAL_VAR(a[1], int64_t) = r;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LZCNT_I4)
                {
                    uint32_t v = LOCAL_VAR(ip[2], uint32_t); uint32_t i; LOCAL_VAR(ip[1], int32_t) = minipal_bit_scan_reverse(&i, v) ? 31 - (int32_t)i : 32;
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_TZCNT_I4)
                {
                    uint32_t v = LOCAL_VAR(ip[2], uint32_t); uint32_t i; LOCAL_VAR(ip[1], int32_t) = minipal_bit_scan_forward(&i, v) ? (int32_t)i : 32;
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_POPCNT_I4)
                {
                    LOCAL_VAR(ip[1], int32_t) = InterpPopCount(LOCAL_VAR(ip[2], uint32_t));
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_LZCNT_I8)
                {
                    uint64_t v = LOCAL_VAR(ip[2], uint64_t); uint32_t i; LOCAL_VAR(ip[1], int32_t) = minipal_bit_scan_reverse64(&i, v) ? 63 - (int32_t)i : 64;
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_TZCNT_I8)
                {
                    uint64_t v = LOCAL_VAR(ip[2], uint64_t); uint32_t i; LOCAL_VAR(ip[1], int32_t) = minipal_bit_scan_forward64(&i, v) ? (int32_t)i : 64;
                    ip += 3;
                    INTOP_NEXT;
                }
                INTOP_CASE(INTOP_J_POPCNT_I8)
                {
                    LOCAL_VAR(ip[1], int32_t) = InterpPopCount(LOCAL_VAR(ip[2], uint64_t));
                    ip += 3;
                    INTOP_NEXT;
                }
