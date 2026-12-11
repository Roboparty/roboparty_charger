/**********************************************************************************
* 看门狗
* 作者：星希望（）
* 日期：2016年1月18日
***********************************************************************************/
#include "Watchdog.h"
#include "stm32f10x_iwdg.h"


/**********************************************************************************
* 看门狗初始化
* 参数：prer - 分频系数（0--6）
*		rlr - 重载值（0--4095）
* 大概溢出时间=((4*2^prer)*rlr)/40 (单位：ms)
***********************************************************************************/
void Watchdog_Init(u8 prer, u16 rlr)
{
#if 0
	IWDG_WriteAccessCmd(IWDG_WriteAccess_Enable);  	//使能对寄存器 I 写操作
	IWDG_SetPrescaler(prer);  						//预分频值
	IWDG_SetReload(rlr);  							//重装载值
	IWDG_ReloadCounter(); 							//按照 IWDG 重装载寄存器的值重装载 IWDG 计数器
	IWDG_Enable();  								//使能
#else
	IWDG->KR = 0X5555;								//使能对IWDG->PR和IWDG->RLR的写
  	IWDG->PR = prer;  								//设置分频系数
  	IWDG->RLR = rlr;  								//从加载寄存器 IWDG->RLR
	IWDG->KR = 0XAAAA;								//reload
  	IWDG->KR = 0XCCCC;								//使能
#endif
}

/**********************************************************************************
* 看门狗 喂狗
***********************************************************************************/
void FeedWatchdog()
{
#if 0
	IWDG_ReloadCounter();
#else
	IWDG->KR = 0XAAAA;//reload
#endif
}


