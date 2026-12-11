/***********************************************************************
* 驱动
*
* 此文件必须保持 BootLoader 与 APP 一致
*
* 作者：星希望532（xxing532）
* 日期：2024年4月29日
***********************************************************************/
#ifndef __Iap_Upgrade_H__
#define __Iap_Upgrade_H__

#include <IAP_io.h>
#include "stdint.h"
#include "Watchdog.h"

#include "Boot_Config.h"
#include "App_sta.h"
#include "IAP_io.h"
#include "Reset_RAM.h"

/*********************************************************************************
* 定义Flash区间
* 应用程序启动地址,偏移量为 0x200（512） 的整数倍
*  |    Boot     |     APP1    |     APP1_bk   | PicoC  |     预留      |
*  |-----64------|-----300-----|------300------|---48---|-----312------|
*  0             64           364             664      712           1024 KB
*********************************************************************************/
#define Boot_Size				(20*1024)  									// BootLoader大小
#define APP1_Size				(50*1024)  									// 运行固件

#define FLASH_Boot_ADDR			(FLASH_BASE)  								// BootLoader
#define FLASH_APP1_ADDR			(FLASH_BASE + Boot_Size) 					// 第1个APP起始地址

#define FLASH_Boot_Config_ADDR	(FLASH_Boot_ADDR + Boot_Size - 1024)		// BootLoader参数地址

#define FLASH_APP1_sta_ADDR		(FLASH_APP1_ADDR + APP1_Size - 1024 - 1024)	// APP1状态地址

void Iap_Upgrade_Init (void);

void iap_load_app (uint32_t appxaddr);			//跳转到APP程序执行
uint8_t IAP_check_firmware (void);
void RCC_All_Disable (void);

#endif

