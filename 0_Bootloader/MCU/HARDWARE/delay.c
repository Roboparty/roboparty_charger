#include "delay.h"
#include "sys.h"

static uint8_t fac_us=0;//us延时倍乘数

/***********************************************************************
* 初始化延迟函数
* 当使用ucos的时候,此函数会初始化ucos的时钟节拍
* SYSTICK的时钟固定为HCLK时钟的1/8
* SYSCLK:系统时钟
***********************************************************************/
void delay_init()	 
{
	u32 reload;
	SysTick_CLKSourceConfig(SysTick_CLKSource_HCLK_Div8);	//选择外部时钟  HCLK/8
	fac_us = SystemCoreClock/8000000;			//为系统时钟的1/8  
	reload = SystemCoreClock/8000000;			//每秒钟的计数次数 单位为K	   
	SysTick->CTRL |= SysTick_CTRL_TICKINT_Msk;	//开启SYSTICK中断
	SysTick->LOAD  = 0xffffffff; 				//每1/OS_TICKS_PER_SEC秒中断一次	
	SysTick->CTRL |= SysTick_CTRL_ENABLE_Msk;  	//开启SYSTICK    
}								    

/***********************************************************************
* 延时nus
* us为要延时的us数.	
***********************************************************************/
void delay_us(u32 nus)
{		
	u32 ticks;
	u32 told,tnow,tcnt = 0;
	u32 reload = SysTick->LOAD;	//LOAD的值	    	 
	ticks = nus*fac_us; 			//需要的节拍数	  		 
	tcnt = 0;
	told = SysTick->VAL;        	//刚进入时的计数器值
	while(1)
	{
		tnow = SysTick->VAL;	
		if(tnow != told)
		{	    
			if(tnow<told)tcnt += told - tnow;//这里注意一下SYSTICK是一个递减的计数器就可以了.
			else tcnt += reload - tnow+told;	    
			told = tnow;
			if(tcnt >= ticks)break;//时间超过/等于要延迟的时间,则退出.
		}  
	}; 									    
}

/***********************************************************************
* 延时nms
* nms:要延时的ms数
***********************************************************************/
void delay_ms(u16 nms)
{	
	delay_us((u32)(nms*1000));
}
































