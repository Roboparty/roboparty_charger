#ifndef __Com_B_U3_io_h__
#define __Com_B_U3_io_h__

#include "Com_B_Fifo_U3.h"
#include "Com_B_Server.h"

extern Com_B_Fifo_U3_t Com_B_Fifo_U3;
extern uint8_t         Com_B_U3_rev_ok;


void Com_B_U3_timer_handler (void);
void Com_B_U3_rec_byte (uint8_t dat);				// 接收一字节


#endif

