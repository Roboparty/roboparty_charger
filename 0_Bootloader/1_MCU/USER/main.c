/*********************************************************************************
* 充电器 Bootloader
* 	上电后首先启动该程序，
*	检查RAM中的标记是否进入bootloader模式，通过串口接收固件并校验，写入flash；
*	引导跳转到APP代码
*
* STM32F103C8T6 @ 72MHz
*	Flash: 64 KByte
*	RAM  : 20 KByte
*
* 资源分配：
*	通信串口 - UART3 - 115200		（已校验）
*		TX : PB10					（已校验）
*		RX : PB11					（已校验）
*
*	485串口 - UART1 - 115200		（未使用）
*		TX : PA.9					（未使用）
*		RX : PA.10					（未使用）
*
*	时间轴定时器 - TIM2				（已校验）
*		时间单位 : 10ms	
*
*	COM_B分帧定时器 - TIM3			（已校验）
*
*	按键
*
*	LED
*
*	看门狗							（已校验）
*
*	STM_Flash						（已校验）
*
* 
* 作者：星希望（xxing532）
* 日期：2017年7月1日
*********************************************************************************/
#include "main.h"

void test(void);


/***********************************************************************
* 主函数
***********************************************************************/
int main(void)
{	
	delay_init();	    	 		// 延时函数初始化

	UART3_rec_hook = Com_B_U3_rec_byte;
	UART3_init(115200);	 			// 串口初始化为115200
		Debug_SendString("\fRoboParty\r\n");
	TIM3_Int_Init(30, 7199);		// 定时器3，时间3ms，用于通信协议分帧

	TIM2_Int_Init(100, 7199);		// 定时器2，任务组10ms中断，100,7199
	key_Init ();
//	buzz_Init();
	LCD_Init();
	
	Com_B_Init();
	Com_Init();
	
	Boot_Cfg_init();
	App_sta_init();
	
	/* 如果是软件复位，则跳转到APP */
	if( 0==Reset_RAM_check() )
	{
		switch( Reset_RAM->next_boot )
		{
			case next_boot_default	: Pag_load (Pag_PWER_ON); 			break;
			case next_boot_fast		: Pag_load (Pag_load_app);			break;
			case next_boot_Upgrade	: Pag_load (Pag_download_PC); 		break;
			case next_bootloader	: Pag_load (Pag_download_PC); 		break;
			default:  break;
		}
		Reset_RAM_disable ();								// 立即清标志，避免下次复位再次进入升级页
	}
	
	// 调试某个功能，不用请屏蔽
//	test();
	
//	Watchdog_Init(4, 4000);			// 时间 = ((4*2^4)*4000)/40 = 6400ms
	
	while(1)
	{
		Com_B_U3_Server ();			// 通信解析 服务
		Com_Server ();				// 通信解析 服务
		PagManage();				// 页面管理
		FeedWatchdog();				// 看门狗喂狗
	}
}

void test(void)
{
	Debug_SendString("Test Pag\r\n");
	
	while(1)
	{
		/* 定时器测试 */
		Debug_SendNum(4, GetTime_s() );
		Debug_SendString("\r\n");
		
		/* LED测试 */
//		LED_test ();
		
		/* 按键测试 */
//		key_test ();
		
		/* 按键测试 */
//		buzz_test();

		/* IAP写入测试 */
// 		iap_Write_Test();
		
		delay_ms(1000);
	}
}


