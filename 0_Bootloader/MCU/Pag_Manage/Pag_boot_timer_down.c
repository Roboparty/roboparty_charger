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
		U1_SendString("Pag_boot_timer_down\r\n");

		// 校验固件CRC
		uint8_t res = IAP_check_firmware ();
		if( 0 != res )
		{
			U1_SendString("APP1 Err: "); U1_SendDec(res); U1_SendString(", firmware_default\r\n");
		}

		Time_down = 2;

		PagMge.time_refresh = GetTime_100ms() + 9;
		PagMge.time_jump = GetTime_100ms() + 30*10;
	}

	/* 页面刷新 */
	if( if_Data_Refresh() )
	{
		U1_SendString("|_"); U1_SendDec(Time_down); U1_SendString("_|");
		Time_down--;
		if( Time_down == 0 )
		{
			U1_SendString("|_"); U1_SendDec(Time_down); U1_SendString("_|\r\n");
			Pag_load( Pag_load_app );
		}
	}

	/* 按键响应 */
	Key_code_em key = key_read();
	if( key )
	{
		switch (key)
		{
			case Key_1		:		break;
			case Key_1_L	:	Pag_load( Pag_PWER_ON );	break;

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
		Pag_load( Pag_desktop );
	}

	/* 页面关闭 */
	if( if_Form_UnLoad() )
	{

	}
}




