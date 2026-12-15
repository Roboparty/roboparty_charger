/********************************************************************************
*  定时器 驱动代码	   								  
*********************************************************************************/

#ifndef __TIMER_H
#define __TIMER_H

#include "sys.h"
#include "stm32f10x_tim.h"

void TIM2_Int_Init(u16 arr, u16 psc);
void TIM3_Int_Init(u16 arr, u16 psc);

/************** 定时器任务管理 用 全局变量 **************/
extern unsigned long Time_100ms;
extern unsigned long Time_10ms;

/********************** 软件定时器 **********************/
/* 结构体 */
typedef struct
{
	uint8_t Enable;			// 定时器使能
	uint32_t Next;			// 下一次闹钟时间

	uint8_t  Reload_Enable;	// 重载使能
	uint32_t Reload_ms;		// 重载值（单位ms）
}Soft_timer_t;

void Timer_Task_Interrupt(void);	// 定时器任务管理支持
void Timer_Task(void);				// 定时器任务管理
u32 GetTime_10ms(void);				// 获取运行时间
u32 GetTime_100ms(void);				// 获取运行时间
u32 GetTime_s(void);				// 获取运行时间

#endif
