
#ifndef __IAP_H__
#define __IAP_H__

#include "sys.h"

#include "stmflash.h"
#include "stm32f10x_flash.h"
#include "IAP_Flash_map.h"

#include "BootLoader_Param.h"
#include "iap_write_allbin.h"
#include "iap_load_app.h"
#include "UART_Upgrade.h"



typedef struct Firmware_Upgrade
{
	u32 lenth;						// 要写入的起始地址
	u16 CheckSum;					// 校验和
	
}Firmware_str;



typedef struct IAP
{
	u32 write_Addr;					// 要写入的起始地址
	u32 write_count;				// 写入统计（包含缓冲区和真实写入）
	u32 flash_write_count;			// 真正写入Flash的字节统计
	u8  rec_buff[STM_SECTOR_SIZE];	// 缓冲区
	u16 rec_buff_n;					// 接收到第几字节
	u16 CheckSum;					// 校验和
	
	Firmware_str Firm;				// 
	
}IAP_str;


extern IAP_str IAP;

typedef void (*iapfun)(void);					// 定义一个函数类型的参数


void iap_Write_Begin(u32 addr_begin, u32 lenth, u32 check_sum);
void iap_Write_Byte(u8 Byte);
void iap_Write_n_Byte(u16 size, const u8 *buf);
void iap_Write_End(void);

void iap_Write_Test(void);


#endif




















