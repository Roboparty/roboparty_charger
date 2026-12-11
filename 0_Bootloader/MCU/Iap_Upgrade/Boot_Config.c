/**************************************************************************************
* 程序说明：BootLoader 参数配置，在 Flash 中保存开机次数、运行时长统计、允许刷写 BootLoader 等参数。
* 调用示例：
*     Boot_Cfg_init();         // 读取参数，必要时恢复默认
*     Boot_Cfg.boot_count++;   // 累计开机次数
*     Boot_Cfg_Write();
*
* 此文件必须保持 BootLoader 与 APP 一致
* 
* 作者：星希望（QQ：411057286）（待完善）
* 2016年1月14日
**************************************************************************************/
#include "Boot_Config.h"
#include "Iap_Upgrade.h"
#include "Reset_RAM.h"
#include "main.h"
#include "timer.h"
#include <stdio.h>
#include <string.h>

#define Boot_Version				202507031 // 保存的参数版本，当版本号改变后，会恢复出厂设置
#define Boot_Version_text			"0.1.3"

Boot_Cfg_t Boot_Cfg;

/****************************************************************************
* 控制 存储器 初始化
*****************************************************************************/
void Boot_Cfg_init(void)
{
	/* 读取保存的参数 */
	Boot_Cfg_Read();
	
	/* 校验参数完整性（未完成） */
	
#if isBootloader
	/* 如果参数未被写入过，或当版本号改变后，会恢复出厂设置：写入默认参数 */
	uint16_t size_param = sizeof Boot_Cfg;
	if(Boot_Cfg.Version != Boot_Version || size_param != Boot_Cfg.Size)
	{
		/* 恢复出厂设置 */
		Boot_Cfg_default();
	}

	if( 0==Reset_RAM_check() && (Reset_RAM->voice_cfg & voice_cfg_hello) )
	{
		Boot_Cfg_Print();
	}
#endif
}																				

/****************************************************************************	
* 控制 存储器 加载默认参数														
*****************************************************************************/	
uint8_t Boot_Cfg_default(void)													
{
	uint16_t i;

	U1_SendString("Boot_Cfg Load default\r\n");
	
	memset(&Boot_Cfg, 0, sizeof Boot_Cfg);

	/* 载入默认参数 */
	strcpy(Boot_Cfg.SoftwareDate, (const char*)Boot_Version_text); // 软件版本号

	Boot_Cfg.Size = sizeof Boot_Cfg;	// 参数结构体大小
	Boot_Cfg.Version = Boot_Version;	// 如果参数未被写入过（刚刷机），则写入默认参数
	
	/* 写入次数 */
	Boot_Cfg.Write_Count = 0;

	Boot_Cfg.Bootloader_permission = 0;	// 默认不允许刷写bootloader
	
	/* 写入 */
	Boot_Cfg_Write();

	return 0;
}

/****************************************************************************
* 打印 存储器 读取所有参数
*****************************************************************************/
void Boot_Cfg_Print(void)
{
	U1_SendString("/**** Boot_Cfg ****/\r\n");
	U1_SendString("Boot Param\r\n");
	U1_SendString("  Version   :  "); U1_SendDec(Boot_Cfg.Version); U1_SendString("\r\n");
	U1_SendString("  Boot_Soft :  "); U1_SendString((u8*)Boot_Cfg.SoftwareDate); U1_SendString("\r\n");
	U1_SendString("  Size      :  "); U1_SendNum(3, sizeof Boot_Cfg); U1_SendString(" Byte\r\n");
	U1_SendString("  Write     :  "); U1_SendDec(Boot_Cfg.Write_Count); U1_SendString(" times\r\n");
	U1_SendString("\r\n");

//	printf("Boot_permis: %d\r\n"			, Boot_Cfg.Bootloader_permission	);
//	U1_SendString("\r\n");

	U1_SendString("/******************/\r\n");
}

/****************************************************************************
* 控制 存储器 读取所有参数
*****************************************************************************/
void Boot_Cfg_Read(void)
{
	STMFLASH_Read (FLASH_Boot_Config_ADDR, (u16*)&Boot_Cfg, sizeof(Boot_Cfg)/2 );
}

/****************************************************************************
* 控制 存储器 保存所有参数
*****************************************************************************/
void Boot_Cfg_Write(void)
{
	/* 写入次数 */
	Boot_Cfg.Write_Count++;
	Boot_Cfg.Bootloader_permission = 0;
	U1_SendString("Boot_Cfg Write, "); U1_SendDec(Boot_Cfg.Write_Count); U1_SendString(" times\r\n");
	STMFLASH_Write (FLASH_Boot_Config_ADDR, (u16*)&Boot_Cfg, sizeof(Boot_Cfg)/2 );
}



