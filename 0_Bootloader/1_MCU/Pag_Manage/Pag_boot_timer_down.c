/*****************************************************************************
* 开机倒计时
*****************************************************************************/
#include "Pag_boot_timer_down.h"
#include "PagManage.h"

/*****************************************************************************
* 开机倒计时
*****************************************************************************/
void Pag_boot_timer_down(void)
{
	static uint8_t Time_down = 0;

	/* 加载页面 */
	if( if_Form_Load() )
	{
		Debug_SendString("Pag_boot_timer_down\r\n");
		
//		LCD_Clrear (0x00);  // 全屏填充 0x00
//		LCD_P6x8Str (0, 7, "boot_timer_down");
		
		// 校验固件CRC
		uint8_t res = IAP_check_firmware ();
		if( 0 != res )
		{
			Debug_SendString("APP1 Err: "); Debug_SendDec(res); Debug_SendString(", firmware_default\r\n");
		}

		Time_down = 2;

		PagMge.time_refresh = GetTime_100ms() + 9;
		PagMge.time_jump = GetTime_100ms() + 30*10;
	}

	/* 页面刷新 */
	if( if_Data_Refresh() )
	{
		Debug_SendString("|_"); Debug_SendDec(Time_down); Debug_SendString("_|");
		Time_down--;
		if( Time_down == 0 )
		{
			Debug_SendString("|_"); Debug_SendDec(Time_down); Debug_SendString("_|\r\n");
			Pag_load( Pag_load_app );
		}
	}

	/* 按键响应 */
	Key_code_em key = key_read();
	if( key )
	{
		switch (key)
		{
//			case Key_1		:	Pag_load( Pag_download_PC );	break;
//			case Key_1_L	:		break;

			default:break;
		}
	}

	/* 也可能在 Com_B 线程里切换到其他页面 */

	/* 定时刷新策略 */
	if( PagMge.time_refresh < GetTime_100ms() )
	{
		PagMge.time_refresh = GetTime_100ms() + 9;
		PagMge.Data_Refresh = 1;
	}

	/* 定时跳转策略 */
	if( PagMge.time_jump < GetTime_100ms() )
	{
		PagMge.time_jump = GetTime_100ms() + 30*10;
		Pag_load( Pag_download_PC );
	}

	/* 页面关闭 */
	if( if_Form_UnLoad() )
	{

	}
}




