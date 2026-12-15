/***********************************************************************
* bootload
*
*
* 调用方式：
*	1. iap_Write_Begin( FLASH_APP1_ADDR );进行相关初始化
*	2. 调用 iap_Write_Byte(u8 Byte);   或者   iap_Write_n_Byte(u16 size, const u8 *buf)
*	3. iap_Write_End();
*
* 作者：星希望
* 日期：2019年3月5日
***********************************************************************/
#include "sys.h"
#include "iap.h"
#include "delay.h"
#include "usart.h"




IAP_str IAP;

void iap_write_appbin(u32 addr, u8 *appbuf, u32 size);

/***********************************************************************
* 开始写入准备，初始化一些参数
* addr : 要写入的地址（需要扇区对齐）
***********************************************************************/
void iap_Write_Begin(u32 addr_begin, u32 lenth, u32 check_sum)
{
	IAP.write_Addr = addr_begin;		// 起始地址
	IAP.write_count = 0;				// 收到数据统计（缓存区 + 已写入）
	IAP.flash_write_count = 0;			// 已写入数据统计
	IAP.rec_buff_n  = 0;				// 缓存区正在接受第几
	IAP.CheckSum = 0;					// 校验和
	
	IAP.Firm.lenth = lenth;
	IAP.Firm.CheckSum = check_sum;
}

/***********************************************************************
* 写入一字节
* 本函数每接收完一个扇区后，将写入到Flash
***********************************************************************/
void iap_Write_Byte(u8 Byte)
{
	IAP.rec_buff[ IAP.rec_buff_n ] = Byte;
	IAP.rec_buff_n++;
	IAP.write_count++;
	IAP.CheckSum += Byte;
	
	/* 接收完一个扇区，写入到Flash */
	if( IAP.rec_buff_n >= STM_SECTOR_SIZE )
	{
		STMFLASH_Write(IAP.write_Addr+IAP.flash_write_count, (u16*)IAP.rec_buff, STM_SECTOR_SIZE/2);	// 此处以2字节为单位，所以要 / 2
		IAP.flash_write_count += STM_SECTOR_SIZE;
		IAP.rec_buff_n = 0;
	}
}

/***********************************************************************
* 写入n字节
***********************************************************************/
void iap_Write_n_Byte(u16 size, const u8 *buf)
{
	u16 i;
	for(i=0; i<size; i++)
	{
		iap_Write_Byte( *buf );
		buf++;
	}
}

/***********************************************************************
* 写入结束
* 最后不足一扇区的数据将调用本函数写入
***********************************************************************/
void iap_Write_End(void)
{
	STMFLASH_Write(IAP.write_Addr+IAP.flash_write_count, (u16*)IAP.rec_buff, IAP.rec_buff_n/2+2);
	IAP.flash_write_count += IAP.rec_buff_n;
	
	if( IAP.Firm.CheckSum != IAP.CheckSum )
	{
		U1_SendString("CheckSum Error\r\n");
	}
}

// void iap_Write_Test(void)
// {
// 	u16 i, j;
// 	char dat[8] = "01234567";
// 	
// 	iap_Write_Begin( FLASH_APP1_ADDR );
// 	
// 	for(j=0; j<10; j++)
// 	{
// 		sprintf(dat, "%8d", j);
// 		for(i=0; i<128; i++)		// 1024 Byte
// 		{
// 			iap_Write_n_Byte(8, (const u8*)dat);
// 		}
// 	}
// 	
// 	
// 	for(i=0; i<64; i++)				// 512 Byte
// 	{
// 		iap_Write_n_Byte(8, "01234567");
// 	}
// 	
// 	iap_Write_End();
// 	
// 	printf("iap_Write_Test End\r\n");
// 	while(1);
// }












