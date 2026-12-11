/*****************************************************************************
* 桌面1
*****************************************************************************/
#include "Pag_load_app.h"
#include "PagManage.h"
#include "string.h"
#include "stdio.h"
#include "Iap_Upgrade.h"

/*****************************************************************************
* 页面 模板
*****************************************************************************/
void Pag_load_app()
{
	/* 加载页面 */
	if( if_Form_Load() )
	{
		Debug_SendString("Pag_load_app\r\n");

#if 0
		// 检车固件标记
		if( 0 == App1_sta.OK )
		{
			Debug_SendString("APP1 not OK\r\n");
			Pag_load( Pag_download_PC );
			return;
		}

		// 校验固件CRC
		if( 0 != IAP_check_firmware () )
		{
			Debug_SendString("APP1.crc Err\r\n");
			Pag_load( Pag_download_PC );
			return;
		}
#endif
		
		//判断是否为0x08XXXXXX
		if (((*(vu32*) (FLASH_APP1_ADDR + 4)) & 0xFF000000) == 0x08000000)
		{
			iap_load_app(FLASH_APP1_ADDR); //执行FLASH APP代码
		}
		else
		{
			Debug_SendString("FLASH_APP1_ADDR Err\r\n");
		}
	}

	/* 页面刷新 */
	if( if_Data_Refresh() )
	{

	}

	/* 按键响应 */

	/* 页面关闭 */
	if( if_Form_UnLoad() )
	{

	}
}




