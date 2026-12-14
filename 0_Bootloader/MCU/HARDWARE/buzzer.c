/***********************************************************************************************
* 按键
***********************************************************************************************/
#include "buzzer.h"
#include "delay.h"

/***********************************************************************
 * 初始化
 ***********************************************************************/
void buzz_Init (void)
{
	GPIO_InitTypeDef GPIO_InitStructure;

	RCC_APB2PeriphClockCmd(RCC_APB2Periph_GPIOA, ENABLE);	//使能GPIOA时钟
	
    GPIO_InitStructure.GPIO_Pin = GPIO_Pin_4; 					//pin
    GPIO_InitStructure.GPIO_Speed = GPIO_Speed_50MHz;
    GPIO_InitStructure.GPIO_Mode = GPIO_Mode_Out_PP;				//复用推挽输出
    GPIO_Init(GPIOA, &GPIO_InitStructure);
	
	buzz = BUZZ_OFF;
}

/*****************************************
* 测试函数
*****************************************/
void buzz_test(void)
{
	buzz_Init ();
	
	while(1)
	{
		buzz = BUZZ_ON;
		delay_ms(500);
		buzz = BUZZ_OFF;
		delay_ms(500);
	}
}




