/***********************************************************************
* 通信服务 硬件相关
*
*
* 作者：星希望
* 日期：2019年9月23日
***********************************************************************/
#include "Com_B_io_U1.h"
#include "string.h"
#include "USART.h"
#include "timer.h"

Com_B_Fifo_U1_t Com_B_Fifo_U1;
uint8_t      	Com_B_U1_rev_ok = 0;

// 移植函数
void Com_B_U1_timer_start()
{
	TIM3->CNT = 0;			//TIM_SetCounter(TIM3, 0);
	TIM_Cmd(TIM3, ENABLE);  //使能TIMx外设
}

// 移植函数
void Com_B_U1_timer_stop()
{
	TIM_Cmd(TIM3, DISABLE);  //使能TIMx外设
}

// 移植函数
void Com_B_U1_timer_handler()
{
//	Debug_SendString("Com_B_U1_timer_handler\r\n");
	
	Com_B_U1_rev_ok++;
	Com_B_U1_timer_stop ();
}

// 移植函数2
// 接收一字节
void Com_B_U1_rec_byte(uint8_t dat)
{
	uint8_t res;
	
	res = Com_B_Fifo_U1_In(&Com_B_Fifo_U1, dat);
	if( res == Com_B_Fifo_U1_Full )
	{
	}

	Com_B_U1_timer_start();
}








