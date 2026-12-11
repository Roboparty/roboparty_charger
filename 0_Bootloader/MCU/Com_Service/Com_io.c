/***********************************************************************
* 通信服务 硬件相关
*
*
* 作者：星希望
* 日期：2019年9月23日
***********************************************************************/
#include <Com_io.h>
#include "Com_Server.h"
#include "usart.h"
#include "Com_Fifo.h"
#include "string.h"

Com_Fifo_t Com_Fifo;

// 移植函数1
// 发送一字节
void Com_send_byte(unsigned char dat)
{
	USART_Send_Byte (USART3, dat);
}

// 移植函数2
// 接收一字节
void Com_rec_byte(uint8_t dat)
{
	uint8_t res;
	
	res = Com_FIFO_In(&Com_Fifo, dat);
	if( res == Com_FIFO_Full )
	{
	}
}

void Com_rec_n_byte(uint8_t *dat, uint16_t n)
{
	while(n--)
	{
		Com_rec_byte(*dat);
		dat++;
	}
}

void Com_send_n_byte(char* dat, int n)
{
	while(n--)
	{
	 	Com_send_byte(*dat);
		dat++;
	}
}

void Com_send_string(char* dat)
{
	while(*dat != 0)
	{
	 	Com_send_byte(*dat);
		dat++;
	}
}












