#ifndef __COM_rec_hand_h__
#define __COM_rec_hand_h__

#include "Com_Fifo.h"


extern Com_Fifo_t Com_Fifo;
extern uint8_t         Com_busy;


void Com_send_byte(unsigned char dat);	// 发送一字节
void Com_rec_byte(uint8_t dat);				// 接收一字节
void Com_rec_n_byte(uint8_t *dat, uint16_t n);
void Com_send_string(char* dat);
void Com_clear_REC(void);




#endif




