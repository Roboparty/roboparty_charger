/*****************************************************************************
* 
*****************************************************************************/
#include "Pag_download_PC.h"
#include "PagManage.h"
#include "string.h"
#include "usart.h"
#include "stdio.h"
#include "Iap_Upgrade.h"
#include "Com_B_Server.h"
#include "Com_Server.h"
#include "Com_B_Send_fun.h"


void lcd_progress_bar_init();
void lcd_progress_bar_set(uint8_t num);


/*****************************************************************************
* 页面 模板
*****************************************************************************/
void Pag_download_PC()
{
	static uint16_t percent = 0, percent_last = 0;	// 千分比

	/* 加载页面 */
	if( if_Form_Load() )
	{
		Debug_SendString("Pag_download_PC\r\n");
		
		LCD_Clrear (0x00);  // 全屏填充 0x00
		LCD_GBK16 (0, 0, "Upgrade");
		LCD_GBK16 (96, 0, "-");
		LCD_GBK16 (120, 0, "%");
		
		// 进度条
		lcd_progress_bar_init ();
		
//		HT1632C_text("Updt");

		percent = 0;
		percent_last = 0;

		PagMge.Data_Refresh = 0;

		PagMge.time_refresh = GetTime_100ms() + 5;
		PagMge.time_jump = GetTime_100ms() + 20*10;	// 无操作跳转时间
	}

	/* 页面刷新 */
	if( if_Data_Refresh() )
	{
		// 进度千分比
		percent = 100 * Com_B_Upgrade.HasRec / Com_B_Upgrade.Size;

		if( percent_last != percent )
		{
			percent_last = percent;

			PagMge.time_jump = GetTime_100ms() + 20*10;	// 无操作跳转时间

			// 显示进度
			LCD_IntNum(96, 0, HowMuchWidth(percent), percent);
			lcd_progress_bar_set (percent);
		}

		//Debug_SendString(Com_B_pack.debug); Debug_SendString("\r\n");
	}

	/* 按键响应 */
	Key_code_em key = key_read();
	if( key )
	{
		switch (key)
		{
			case Key_1		:		break;

			default:break;
		}
	}

	/* 定时刷新策略 */
	if( PagMge.time_refresh < GetTime_100ms() )
	{
		PagMge.time_refresh = GetTime_100ms() + 4;
		PagMge.Data_Refresh = 1;
	}

	/* 定时跳转策略 */
	if( PagMge.time_jump < GetTime_100ms() )
	{
		PagMge.time_jump = GetTime_100ms() + 3*10;
		Debug_SendString("Timeout return\r\n");
		Debug_SendString(Com_B_pack.debug); Debug_SendString("\r\n");
	}

	/* 页面关闭 */
	if( if_Form_UnLoad() )
	{
		Com_Server_data.enable = 1;
	}
}

/******************************************
* 显示进度条
******************************************/
void lcd_progress_bar_init()
{
	uint8_t x, y;
	
	y = 3;
	LCD_Set_Address(12, y);
	LCD_WrDat(0xff);
	LCD_WrDat(0x81);
	
	for(x=0; x<100; x++)
	{
		LCD_WrDat(0x81);	
	}
	
	LCD_WrDat(0x81);
	LCD_WrDat(0xff);
}

void lcd_progress_bar_set(uint8_t num)
{
	uint8_t x, y;
	
	y = 3;
	LCD_Set_Address(14, y);
	
	for(x=0; x<num; x++)
	{
		LCD_WrDat(0xbd);	// 1011 1101
	}
}

