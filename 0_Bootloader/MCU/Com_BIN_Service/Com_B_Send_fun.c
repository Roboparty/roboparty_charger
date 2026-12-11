/***********************************************************************
* 驱动
*
* 作者：星希望532（xxing532）
* 日期：2024年4月29日
***********************************************************************/
#include "Com_B_Send_fun.h"
#include "usart.h"
#include "string.h"
#include "key.h"
#include "PagManage.h"
#include "timer.h"

// 移植函数1
// 发送一字节
void Com_B_send_byte(Com_B_Role_em Role_RX, unsigned char dat)
{
	USART_Send_Byte (USART1, dat);
}

void Com_B_send_n_byte(Com_B_Role_em Role_RX, char* dat, int n)
{
	while(n--)
	{
	 	Com_B_send_byte(Role_RX, *dat);
		dat++;
	}
}

void Com_B_send_string(Com_B_Role_em Role_RX, char* dat)
{
	while(*dat != 0)
	{
	 	Com_B_send_byte(Role_RX, *dat);
		dat++;
	}
}




