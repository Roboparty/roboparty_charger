/*****************************************************************************
* 桌面1
*****************************************************************************/
#include "Pag_desktop.h"
#include "PagManage.h"

/*****************************************************************************
* 页面 模板
*****************************************************************************/
void Pag_desktop(void)
{
	/* 加载页面 */
	if( if_Form_Load() )
	{
		Debug_SendString("Pag_desktop\r\n");
		
		LCD_Clrear (0x00);  // 全屏填充 0x00
		LCD_P6x8Str(0, 0, "desktop");

		PagMge.time_refresh = GetTime_100ms() + 9;
		PagMge.time_jump = GetTime_100ms() + 60*10;	// 无操作跳转时间
	}

	/* 页面刷新 */
	if( if_Data_Refresh() )
	{

	}

	/* 按键响应 */
	Key_code_em key = key_read();
	if( key )
	{
		switch (key)
		{
			case Key_1		:
			case Key_1_L	:	Pag_load( Pag_PWER_ON );	// 任意按键开机
								break;

			default:break;
		}
	}

	/* 定时刷新策略 */
	if( PagMge.time_refresh < GetTime_100ms() )
	{
		PagMge.time_refresh = GetTime_100ms() + 9;
		PagMge.Data_Refresh = 1;
	}

	/* 定时跳转策略 */
	if( PagMge.time_jump < GetTime_100ms() )
	{
		PagMge.time_jump = GetTime_100ms() + 3*10;
	}

	/* 页面关闭 */
	if( if_Form_UnLoad() )
	{

	}
}




