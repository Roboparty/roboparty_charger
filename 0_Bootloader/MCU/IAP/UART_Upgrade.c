/*****************************************************************************************
* 驱动
*
* 作者：星希望（）
* 日期：
*****************************************************************************************/
#include "UART_Upgrade.h"
#include "iap.h"
#include "usart.h"
#include "timer.h"
#include "string.h"

#define BIN_Com_width	64

u8  BIN_Com_REC[ BIN_Com_width ];//
u16 BIN_Com_REC_n = 0;
u32 BIN_Com_REC_time = 0;
u8  BIN_Com_flg = 0;

static u8  *Pack_head, *Pack_dat, *Pack_end;

static u32 Pack_num;
static u32 Lenth;
static u16 Check_sum;

/***********************************************************************
* 
***********************************************************************/
void UART_Upgrade_Init(void)
{
	BIN_Com_REC_n = 0;
	BIN_Com_REC_time = 0;
	BIN_Com_flg = 0;
	
	UART1_rec_hook = BIN_Com_rec_byte;
	UART1_init(115200);	 			// 串口初始化为115200
}

// 移植函数1
// 发送一字节
void BIN_Com_send_byte(unsigned char dat)
{
	USART_Send_Byte(USART1, dat);
}
 
void BIN_Com_send_n_byte(unsigned int n, unsigned char *s)
{
    while (n--)                  //检测字符串结束标志
    {
        BIN_Com_send_byte(*s++);         //发送当前字符
    }
}

// 移植函数2
// 接收一字节
void BIN_Com_rec_byte(u8 dat)
{
	u8 i;
	
	BIN_Com_REC[ BIN_Com_REC_n ] = dat;//
	
	/* 收到帧尾 */
	if( BIN_Com_REC_n>10 && 
		BIN_Com_REC[BIN_Com_REC_n   ]==0xff && 
		BIN_Com_REC[BIN_Com_REC_n- 1]==0xfe &&
		BIN_Com_REC[BIN_Com_REC_n-10]==0xfe && 
		BIN_Com_REC[BIN_Com_REC_n-11]==0xff
		)
	{
		Pack_head = &BIN_Com_REC[BIN_Com_REC_n-11];
		Pack_dat  = &BIN_Com_REC[BIN_Com_REC_n- 9];
		Pack_end  = &BIN_Com_REC[BIN_Com_REC_n- 1];
		
		Pack_num = Pack_dat[0]<<16 | Pack_dat[1]<<8 | Pack_dat[2];
		
		if( Pack_num == 0x0 )			// 第0个包升级概览包
		{
			Lenth     = Pack_dat[3]<<16 | Pack_dat[4]<<8 | Pack_dat[5];
			Check_sum = Pack_dat[6]<<8  | Pack_dat[7];
			iap_Write_Begin( FLASH_APP1_ADDR, Lenth, Check_sum);
			BIN_Com_send_n_byte(12, Pack_head);
		}
		else if( Pack_num == 0xffffff )	// 结束数据包
		{
			iap_Write_End();
			Sys_Soft_Reset();
			//iap_load_app( FLASH_APP1_ADDR );
			BIN_Com_send_n_byte(12, Pack_head);
		}
		else							// 数据包
		{
			iap_Write_n_Byte(5, Pack_dat + 3);
			BIN_Com_send_n_byte(12, Pack_head);
		}
		
		BIN_Com_clear_REC();
	}
	
	/* 指向下一字节 */
	BIN_Com_REC_n++;
}

void BIN_Com_clear_REC(void)
{
	BIN_Com_flg = 0;
	BIN_Com_REC_time = 0;
	BIN_Com_REC_n = 0;
}

