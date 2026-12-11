/***********************************************************************************************
* 按键
***********************************************************************************************/
#include "led.h"
#include "delay.h"

/***********************************************************************
 * 初始化
 ***********************************************************************/
void LED_Init (void)
{
	GPIO_InitTypeDef GPIO_InitStructure;

	RCC_APB2PeriphClockCmd(RCC_APB2Periph_GPIOA | RCC_APB2Periph_GPIOB, ENABLE);	//使能时钟
	
    GPIO_InitStructure.GPIO_Pin = GPIO_Pin_6 | GPIO_Pin_7; 					//pin
    GPIO_InitStructure.GPIO_Speed = GPIO_Speed_50MHz;
    GPIO_InitStructure.GPIO_Mode = GPIO_Mode_Out_PP;				//复用推挽输出
    GPIO_Init(GPIOA, &GPIO_InitStructure);
	
    GPIO_InitStructure.GPIO_Pin = GPIO_Pin_0; 					//pin
    GPIO_Init(GPIOB, &GPIO_InitStructure);
}

/*****************************************
* 测试函数
*****************************************/
void LED_test(void)
{
	LED_Init ();
	
	while(1)
	{
		LED_1 = LED_ON;	delay_ms(100);	LED_1 = LED_OFF;
		LED_2 = LED_ON;	delay_ms(100);  LED_2 = LED_OFF;
		LED_3 = LED_ON;	delay_ms(100);  LED_3 = LED_OFF;
	}
}




