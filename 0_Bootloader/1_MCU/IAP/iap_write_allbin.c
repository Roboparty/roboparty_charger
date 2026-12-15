/***********************************************************************
* 将bin文件写入到Flash中
* 适用于已接收完bin文件的方式
* 
* 
* 
***********************************************************************/
#include "iap_write_allbin.h"


u16 iapbuf[STM_SECTOR_SIZE/2];

/***********************************************************************
* appxaddr:应用程序的起始地址
* appbuf:应用程序CODE
* appsize:应用程序大小(字节)
***********************************************************************/
void iap_write_appbin(u32 addr, u8 *appbuf, u32 size)
{
	u16 t;
	u16 i=0;
	u16 temp;
	u32 fwaddr = addr;//当前写入的地址
	u8 *dfu = appbuf;
	
	for(t=0; t<size; t+=2)
	{						    
		temp  = (u16)dfu[1] << 8;
		temp += (u16)dfu[0];
		dfu  += 2;					//偏移2个字节
		iapbuf[i++] = temp;
		
		if(i==1024)
		{
			i = 0;
			STMFLASH_Write(fwaddr, iapbuf, STM_SECTOR_SIZE/2);	// 此处以2字节为单位，所以要 / 2
			fwaddr += STM_SECTOR_SIZE;// 偏移一个扇区
		}
	}
	if( i )
	{
		STMFLASH_Write(fwaddr, iapbuf, i);//将最后的一些内容字节写进去
	}
}



