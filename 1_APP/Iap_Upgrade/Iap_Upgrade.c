/***********************************************************************
* 程序说明：IAP 升级主控，固件 CRC 校验、从备份区恢复默认固件、跳转 APP 及复位原因查询。
* 调用示例：
*     Iap_Upgrade_Init();
*     if (IAP_check_firmware() != 0) firmware_default(); // 损坏则恢复备份
*     iap_load_app(FLASH_APP1_ADDR);  // 跳转到 APP
*
* 此文件必须保持 BootLoader 与 APP 一致
*
* 作者：星希望532（xxing532）
* 日期：2024年4月29日
***********************************************************************/
#include "Iap_Upgrade.h"
#include "stdio.h"



