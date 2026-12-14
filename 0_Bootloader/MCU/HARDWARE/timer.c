/***********************************************************************************
* 定时器 驱动代码
*
* TIME2 中断 已校验
*
* 作者：星希望（xxing532）
* 日期：2015年8月6日
************************************************************************************/
#include "timer.h"
#include "stm32f10x_tim.h"
#include "usart.h"


/* 定时器任务管理 用 全局变量 */
unsigned long Time_10ms = 0;

/*************************************************  定时器2  *******************************************************/
/************************************************************************
* 通用定时器2中断初始化
* 这里时钟选择为APB1的2倍，而APB1为36M
* arr：自动重装值。
* psc：时钟预分频数
* 这里使用的是定时器3
***********************************************************************/
void TIM2_Int_Init(u16 arr, u16 psc)
{
    TIM_TimeBaseInitTypeDef  TIM_TimeBaseStructure;
	NVIC_InitTypeDef NVIC_InitStructure;

	RCC_APB1PeriphClockCmd(RCC_APB1Periph_TIM2, ENABLE); //时钟使能

	TIM_TimeBaseStructure.TIM_Period = arr; 		//设置在下一个更新事件装入活动的自动重装载寄存器周期的值	 计数到5000为500ms
	TIM_TimeBaseStructure.TIM_Prescaler =psc; 		//设置用来作为TIMx时钟频率除数的预分频值  10Khz的计数频率  
	TIM_TimeBaseStructure.TIM_ClockDivision = 0; 	//设置时钟分割:TDTS = Tck_tim
	TIM_TimeBaseStructure.TIM_CounterMode = TIM_CounterMode_Up;  //TIM向上计数模式
	TIM_TimeBaseInit(TIM2, &TIM_TimeBaseStructure); //根据TIM_TimeBaseInitStruct中指定的参数初始化TIMx的时间基数单位
 
	TIM_ITConfig(TIM2,TIM_IT_Update,ENABLE ); 		//使能指定的TIM2中断,允许更新中断

	NVIC_InitStructure.NVIC_IRQChannel = TIM2_IRQn;  //TIM2中断
	NVIC_InitStructure.NVIC_IRQChannelPreemptionPriority = 0;  //先占优先级0级
	NVIC_InitStructure.NVIC_IRQChannelSubPriority = 3;  //从优先级3级
	NVIC_InitStructure.NVIC_IRQChannelCmd = ENABLE; //IRQ通道被使能
	NVIC_Init(&NVIC_InitStructure);  				//根据NVIC_InitStruct中指定的参数初始化外设NVIC寄存器

	TIM_Cmd(TIM2, ENABLE);  //使能TIMx外设
}

/***********************************************************************
* 定时器2中断服务程序
***********************************************************************/
void TIM2_IRQHandler(void)   //TIM2中断
{
	if (TIM_GetITStatus(TIM2, TIM_IT_Update) != RESET) //检查指定的TIM中断发生与否:TIM 中断源 
	{
		TIM_ClearITPendingBit(TIM2, TIM_IT_Update  );  //清除TIMx的中断待处理位:TIM 中断源 
		// 以下为用户代码
		Timer_Task_Interrupt();
	}
}


/*************************************************  定时器3  *******************************************************/
/***********************************************************************
* 通用定时器3中断初始化
* 这里时钟选择为APB1的2倍，而APB1为36M
* arr：自动重装值。
* psc：时钟预分频数
***********************************************************************/
void TIM3_Int_Init(u16 arr, u16 psc)
{
    TIM_TimeBaseInitTypeDef  TIM_TimeBaseStructure;
	NVIC_InitTypeDef NVIC_InitStructure;

	RCC_APB1PeriphClockCmd(RCC_APB1Periph_TIM3, ENABLE); //时钟使能

	TIM_TimeBaseStructure.TIM_Period = arr; 		//设置在下一个更新事件装入活动的自动重装载寄存器周期的值	 计数到5000为500ms
	TIM_TimeBaseStructure.TIM_Prescaler =psc; 		//设置用来作为TIMx时钟频率除数的预分频值  10Khz的计数频率  
	TIM_TimeBaseStructure.TIM_ClockDivision = 0; 	//设置时钟分割:TDTS = Tck_tim
	TIM_TimeBaseStructure.TIM_CounterMode = TIM_CounterMode_Up;  //TIM向上计数模式
	TIM_TimeBaseInit(TIM3, &TIM_TimeBaseStructure); //根据TIM_TimeBaseInitStruct中指定的参数初始化TIMx的时间基数单位

	TIM_ITConfig(TIM3,TIM_IT_Update, ENABLE); 		//使能指定的TIM3中断,允许更新中断

	NVIC_InitStructure.NVIC_IRQChannel = TIM3_IRQn;  //TIM3中断
	NVIC_InitStructure.NVIC_IRQChannelPreemptionPriority = 0;  //先占优先级0级
	NVIC_InitStructure.NVIC_IRQChannelSubPriority = 3;  //从优先级3级
	NVIC_InitStructure.NVIC_IRQChannelCmd = ENABLE; //IRQ通道被使能
	NVIC_Init(&NVIC_InitStructure);  				//根据NVIC_InitStruct中指定的参数初始化外设NVIC寄存器

//	TIM_Cmd(TIM3, ENABLE);  //使能TIMx外设
}

/***********************************************************************
* 定时器3中断服务程序
***********************************************************************/
void TIM3_IRQHandler(void)   //TIM3中断
{
	void Com_B_U3_timer_handler(void);

	if (TIM_GetITStatus(TIM3, TIM_IT_Update) != RESET) //检查指定的TIM中断发生与否:TIM 中断源 
	{
		TIM_ClearITPendingBit(TIM3, TIM_IT_Update  );  //清除TIMx的中断待处理位:TIM 中断源 
		// 以下为用户代码
		Com_B_U3_timer_handler ();
	}
}

/********************************************** 定时器任务管理 **************************************************/
/************************************************************
* 定时器任务管理定时任务
*************************************************************/
void Timer_Task_Interrupt()
{
	Time_10ms++;
}

/*************************************************************
* 定时器任务管理 获取运行时间
*************************************************************/
u32 GetTime_10ms()	// 10ms
{
	return Time_10ms;
}

u32 GetTime_100ms()	// 100ms
{
	return Time_10ms/10;
}

u32 GetTime_s()
{
	return Time_10ms/100;
}

/*************************************************************
* 软件定时器初始化
*************************************************************/
void Soft_timer_init (Soft_timer_t *p, uint8_t Enable, uint8_t Reload_Enable, uint32_t Reload_ms)
{
	p->Enable        = Enable;
	p->Reload_Enable = Reload_Enable;
	p->Reload_ms     = Reload_ms;
	p->Next          = GetTime_10ms() + p->Reload_ms/10;
}

/*************************************************************
* 软件定时器 时间是否到
* 1 到达触发时间
* 0 不满足触发条件
*************************************************************/
uint8_t Soft_timer_if_out (Soft_timer_t *p)
{
	if( 0==p->Enable )
	{
		return 0;
	}

	if( p->Next <= GetTime_10ms() )
	{
		if( p->Reload_Enable )
		{
			p->Next = GetTime_10ms() + p->Reload_ms/10;
		}
		return 1;
	}
	else
	{
		return 0;
	}
}

/*************************************************************
* 软件定时器 测试
*************************************************************/
void Soft_timer_test ()
{
	Soft_timer_t St_test;

	Soft_timer_init (&St_test, 1, 1, 1000);

	while(1)
	{
		if( Soft_timer_if_out (&St_test) )
		{
			Debug_SendNum(4, GetTime_s() );
			Debug_SendString("\r\n");
		}
	}
}








