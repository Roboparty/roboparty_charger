/***********************************************************************
* 程序说明：IAP 升级的 Flash 硬件操作层，接收升级数据帧时执行扇区擦除与写 Flash（RAMCODE 段）。
* 调用示例：
*     COM_B_IAP_Begin_handler("app.bin", FLASH_APP1_ADDR, size, crc); // 首帧擦扇区
*     COM_B_IAP_data_handler("app.bin", FLASH_APP1_ADDR+off, buff, 128); // 逐帧写入
*     COM_B_IAP_End_handler();  // 结束帧
* 移植相关函数
*
* 作者：星希望
* 日期：2024年4月29日
***********************************************************************/
#include "IAP_io.h"
#include "Iap_Upgrade.h"
#include "Boot_Config.h"
#include "CRC16_Modbus.h"
#include "stdlib.h"
#include "stdio.h"
#include "string.h"
#include "stmflash.h"
#include "uSart.h"
#include "delay.h"
#include "Iap_Upgrade.h"
#include "PagManage.h"


/***********************************************************************
 * 收到第1帧，
 * 需要创建文件，
 * 参数 Name 和 Addr 二选一，（如果对接的是文件系统，使用Name，如果对接的是flash，使用Addr）
 ***********************************************************************/
uint8_t COM_B_IAP_Begin_handler (uint8_t *Name, uint32_t Addr, uint32_t Size, uint16_t Crc)
{
	/* 擦除 sector */
	FLASH_Status res;
	uint32_t i, count;

	count = Size / STM_SECTOR_SIZE;
	if( (Size % STM_SECTOR_SIZE) > 0 )// 是否有最后一个sector
	{
		count++;
	}

	FLASH_Unlock ();
	for(i=0; i<count; i++)
	{
		res = FLASH_ErasePage(Addr + i * STM_SECTOR_SIZE);//擦除这个扇区
		if( res != FLASH_COMPLETE )
		{
			Debug_SendString("Err flash_sector_erase "); Debug_SendDec(res); Debug_SendString("\r\n");
			FLASH_Lock ();
			return 1;
		}
	}

	FLASH_Lock ();

	return 0;
}

/***********************************************************************
 * 收到数据帧，
 * 需要保存数据
 * 参数 Name 和 Addr 二选一，（如果对接的是文件系统，使用Name，如果对接的是flash，使用Addr）
 ***********************************************************************/
uint8_t COM_B_IAP_data_handler (uint8_t *Name, uint32_t Addr, uint8_t *buff, uint32_t size)
{
	/* Write Flash */
	FLASH_Unlock ();
	STMFLASH_Write_NoCheck (Addr, (uint16_t*) buff, size / 2);
	FLASH_Lock ();

	return 0;
}

/***********************************************************************
 * 接收结束
 * 关闭文件，执行校验操作
 ***********************************************************************/
uint8_t COM_B_IAP_End_handler ()
{

	return 0;
}

void IAP_handler_write_test(void)
{
	uint8_t FileName[] = "demo.bin";
	uint16_t FileSize = 100;

	uint16_t i, count;
	uint8_t buff[129];

	COM_B_IAP_Begin_handler(FileName, 0, FileSize, 0);

	count = FileSize / 128;
	for(i=0; i<count; i++)
	{
		memset(buff, (i%10)+'0', sizeof buff);
		buff[128] = 0;
		COM_B_IAP_data_handler(FileName, i*128, buff, 128);
	}

	// 最后一包
	if( FileSize % 128 > 0)
	{
		memset(buff, (i%10)+'0', sizeof buff);
		buff[128] = 0;
//		COM_B_IAP_End_handler(i*128, buff, FileSize % 128);
	}
}
