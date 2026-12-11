/***********************************************************************************************
* 按键
***********************************************************************************************/
#include "key.h"
#include "usart.h"
#include "timer.h"
#include "stdio.h"
#include "delay.h"

uint8_t     key_flg = 0;
Key_code_em key_code = 0;
uint8_t     key_1_last=1;

/***********************************************************************
 * 初始化
 ***********************************************************************/
void key_Init (void)
{
#if 1
	GPIO_InitTypeDef GPIO_InitStructure;

	RCC_APB2PeriphClockCmd(RCC_APB2Periph_GPIOA, ENABLE);	//使能GPIOA时钟
	
    GPIO_InitStructure.GPIO_Pin = GPIO_Pin_5; 					//pin
    GPIO_InitStructure.GPIO_Speed = GPIO_Speed_50MHz;
    GPIO_InitStructure.GPIO_Mode = GPIO_Mode_IPU;				//复用推挽输出
    GPIO_Init(GPIOA, &GPIO_InitStructure);
#else
	// 使能PORTA口时钟  
	RCC->APB2ENR |= RCC_APB2ENR_IOPAEN;   

	// 2. 配置 PA5 模式：PA5 在 CRL（pin0~7），占 bit[23:20]
	GPIOA->CRL &= ~(0xFu << 20);   /* 先清掉 MODE5[21:20] 与 CNF5[23:22] */
	GPIOA->CRL |=  (0x8u << 20);   /* CNF5=10 上/下拉输入，MODE5=00 输入模式 */

	// 3. 上/下拉选择：ODR 对应位写 1 才是上拉，写 0 是下拉
	GPIOA->ODR |= (1u << 5);
#endif
}

/***********************************************************************
*
***********************************************************************/
void key_event(Key_code_em key)
{
	if( key )
	{
		key_code = key;
		key_flg  = 1;
	}
}

/***********************************************************************
*
***********************************************************************/
void key_scan(void)
{
	uint8_t key_sta;
	static uint32_t time_last = 0;		// 用于长按判断
	static uint32_t time_DW = 0;		// 长按后进行长时间累加

	if( time_last+15>GetTime_10ms() )	return;

	/* key_1 */
	key_sta = key_1_read();
	if		( key_1_last==1 && key_sta==0 )	// 按下
	{
		key_1_last 	= 0;
		key_event(Key_1);
		time_DW=time_last=GetTime_10ms();
	}
	else if	( key_1_last==0 && key_sta==0 )	// 持续按下
	{
		if( (GetTime_10ms()-time_DW)>120 && (GetTime_10ms()-time_last)>4)
		{
			key_1_last	= 0;
			key_event(Key_1_L);
			time_last = GetTime_10ms();
		}
	}
	else if	( key_1_last==0 && key_sta==1 )	// 松开
	{
		key_1_last = 1;
	}
}

/*****************************************
* 服务
*****************************************/
Key_code_em key_read(void)
{
	/* 本程序执行周期：100ms */
#if 1
	static uint32_t time_next = 0;
	if( time_next < GetTime_100ms() )
	{
		time_next = GetTime_100ms();
	}
	else
	{
		return 0;
	}
#endif

	key_scan();
	if( key_flg )
	{
		key_flg = 0;
		return key_code;
	}
	else
	{
		return 0;
	}
}

/*****************************************
* 测试函数
*****************************************/
void key_test(void)
{
	key_Init();

	while(1)
	{
		Key_code_em key = key_read();
		if( key )
		{
			//printf ("ch %2d: %4d key\r\n", 14, ADC_filter (14));
			switch (key)
			{
				case Key_1		:	Debug_SendString("Key_1\r\n");	break;
				case Key_1_L	:	Debug_SendString("Key_1_L\r\n");	break;

				default:break;
			}
		}

		delay_ms(10);
	}
}




