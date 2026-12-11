/**********************************************************************************
* STM32 FLASH 驱动代码	   
*
* 主存储器：存放代码和数据常数（如 const 类型的数据）。
* 	对于大容量产品，其被划分为 256 页，每页 2K 字节。
*	对于小容量和中容量产品则每页只有 1K 字节。
*	更换单片机时请修改宏定义  STM32_FLASH_SIZE  STM_SECTOR_SIZE
*
*
* 
***********************************************************************************/
#include "stmflash.h"
#include "stm32f10x_flash.h"
#include "delay.h"
#include "usart.h"
#include "Watchdog.h"


u16 STMFLASH_BUF[STM_SECTOR_SIZE/2];//最多是2K字节

/***************************************************************
* 读取指定地址的半字(16位数据)
* faddr:读地址(此地址为2的倍数)
* 返回值:对应数据
****************************************************************/
u16 STMFLASH_ReadHalfWord(u32 faddr)
{
	if( (faddr%2) != 0)	faddr += 1;// 若不是偶数，则＋1
	return *(vu16*)faddr; 
}

/***************************************************************************************
* 不检查的写入
* WriteAddr:起始地址
* pBuffer:数据指针
* NumToWrite:半字(16位)数
***************************************************************************************/
void STMFLASH_Write_NoCheck(u32 WriteAddr, u16 *pBuffer, u16 len)   
{ 			 		 
	u16 i;
	for(i=0; i<len; i++)
	{
		FLASH_ProgramHalfWord(WriteAddr, pBuffer[i]);
	    WriteAddr += 2;//地址增加2.
	}
} 

/***************************************************************************************
* 从指定地址开始写入指定长度的数据
* 参数：WriteAddr:起始地址(此地址必须为2的倍数!!)
* 		pBuffer:数据指针
* 		NumToWrite:半字(16位)数(就是要写入的16位数据的个数)
***************************************************************************************/
void STMFLASH_Write(u32 WriteAddr, u16 *pBuffer, u16 len)
{
	u32 secpos;	   //扇区地址
	u16 secoff;	   //扇区内偏移地址(16位字计算)
	u16 secremain; //扇区内剩余地址(16位字计算)
 	u16 i;    
	u32 offaddr;   //去掉0x08000000后的地址
	
	if(WriteAddr<STM32_FLASH_BASE||(WriteAddr>=(STM32_FLASH_BASE+1024*STM32_FLASH_SIZE)))return;//非法地址
	
	FLASH_Unlock();							//解锁
	offaddr	= WriteAddr-STM32_FLASH_BASE;		//实际偏移地址.
	secpos	= offaddr/STM_SECTOR_SIZE;			//扇区地址  0~127 for STM32F103RBT6
	secoff	= (offaddr%STM_SECTOR_SIZE)/2;		//在扇区内的偏移(2个字节为基本单位.)
	secremain = STM_SECTOR_SIZE/2-secoff;		//扇区剩余空间大小   
	if(len <= secremain)	secremain = len;//不大于该扇区范围
	while(1) 
	{	
		STMFLASH_Read(secpos*STM_SECTOR_SIZE+STM32_FLASH_BASE,STMFLASH_BUF,STM_SECTOR_SIZE/2);//读出整个扇区的内容
		for(i=0;i<secremain;i++)//校验数据
		{
			if(STMFLASH_BUF[secoff+i]!=0XFFFF)break;//需要擦除
		}
		if(i<secremain)//需要擦除
		{
			FLASH_ErasePage(secpos*STM_SECTOR_SIZE+STM32_FLASH_BASE);//擦除这个扇区
			for(i=0;i<secremain;i++)//复制
			{
				STMFLASH_BUF[i+secoff]=pBuffer[i];	  
			}
			STMFLASH_Write_NoCheck(secpos*STM_SECTOR_SIZE+STM32_FLASH_BASE,STMFLASH_BUF,STM_SECTOR_SIZE/2);//写入整个扇区  
		}else STMFLASH_Write_NoCheck(WriteAddr,pBuffer,secremain);//写已经擦除了的,直接写入扇区剩余区间. 				   
		if(len == secremain)	break;//写入结束了
		else//写入未结束
		{
			secpos++;				//扇区地址增1
			secoff=0;				//偏移位置为0 	 
		   	pBuffer += secremain;  	//指针偏移
			WriteAddr += secremain;	//写地址偏移	   
		   	len -= secremain;	//字节(16位)数递减
			if(len > (STM_SECTOR_SIZE/2))	secremain = STM_SECTOR_SIZE/2;//下一个扇区还是写不完
			else secremain = len;//下一个扇区可以写完了
		}
	};
	FLASH_Lock();//上锁
}

/***************************************************************************************
* 从指定地址开始读出指定长度的数据
* ReadAddr:起始地址
* pBuffer:数据指针
* NumToWrite:半字(16位)数
***************************************************************************************/
void STMFLASH_Read(u32 ReadAddr,u16 *pBuffer, u16 len)   	
{
	u16 i;
	for(i=0; i<len; i++)
	{
		pBuffer[i] = STMFLASH_ReadHalfWord(ReadAddr);//读取2个字节
		ReadAddr += 2;//偏移2个字节 
	}
}

// /*************************************************************************
// * STM_Flash测试函数
// * 供开发人员用
// * 星希望
// *************************************************************************/
// void StmFlashTest(void) 
// {
// 	#define FLASH_SAVE_ADDR  0x08007c00 				// 设置FLASH 保存地址(必须为偶数)
// 	
// 	const u8 TEXT_Buffer[] = "STM32 FLASH TEST\r\n";
// 	u8 datatemp[sizeof(TEXT_Buffer)];

// 	STMFLASH_Write(FLASH_SAVE_ADDR, (u16*)&TEXT_Buffer, sizeof(TEXT_Buffer) );
// 	STMFLASH_Read (FLASH_SAVE_ADDR, (u16*)&datatemp, 	sizeof(TEXT_Buffer) );
// 	
// 	while(1)
// 	{
// 		printf("%s", datatemp);
// 		delay_ms(1000);
// 		FeedWatchdog();		// 看门狗喂狗
// 	}
// }

