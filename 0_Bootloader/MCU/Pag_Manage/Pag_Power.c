/*****************************************************************************
* 桌面1
*****************************************************************************/
#include "Pag_Power.h"
#include "PagManage.h"
#include "Iap_Upgrade.h"
#include "string.h"
#include "stdio.h"
#include "delay.h"

/*****************************************************************************
* 页面 模板
*****************************************************************************/
void Pag_PWER_ON(void)
{
	/* 加载页面 */
	if( if_Form_Load() )
	{
		Debug_SendString("Pag_POWER_ON\r\n");

//		HT1632C_icon_24x8(icon_water);

		PagMge.time_refresh = GetTime_100ms() + 9;
		PagMge.time_jump   = GetTime_100ms() + 1;
	}

	/* 页面刷新 */
	if( if_Data_Refresh() )
	{

	}

	/* 按键响应 */

	/* 定时刷新策略 */
	if( PagMge.time_refresh < GetTime_100ms() )
	{
		PagMge.time_refresh = GetTime_100ms() + 4;
		PagMge.Data_Refresh = 1;
	}

	/* 定时跳转策略 */
	if( PagMge.time_jump < GetTime_100ms() )
	{
		PagMge.time_jump = GetTime_100ms() + 1;
		Pag_load( Pag_boot_timer_down );
	}

	/* 页面关闭 */
	if( if_Form_UnLoad() )
	{

	}
}
