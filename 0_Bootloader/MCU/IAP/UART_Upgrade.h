/*****************************************************************************************
* 驱动
*****************************************************************************************/
#ifndef __UART_Upgrade_H__
#define __UART_Upgrade_H__

#include "sys.h"


extern u8  BIN_Com_REC[];//
extern u16 BIN_Com_REC_n;
extern u32 BIN_Com_REC_time;
extern u8  BIN_Com_flg;


void UART_Upgrade_Init(void);

void BIN_Com_Server(void);
void BIN_Com_rec_byte(u8 dat);
void BIN_Com_clear_REC(void);



#endif 
