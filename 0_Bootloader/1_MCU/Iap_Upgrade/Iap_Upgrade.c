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
#include "Boot_Config.h"
#include "Iap_Upgrade.h"
#include "CRC16_Modbus.h"
#include "PagManage.h"
#include "stdio.h"
#include "delay.h"
#include "uSart.h"
#include "stmflash.h"

#include "Com_Server.h"


/***********************************************************************
 * 初始化
 ***********************************************************************/
void Iap_Upgrade_Init (void)
{

}

/***********************************************************************
 * 跳转到应用程序段
 * appxaddr:用户代码起始地址.
 ***********************************************************************/
typedef void (*iapfun)(void);					// 定义一个函数类型的参数
iapfun jump2app;
void iap_load_app (uint32_t appxaddr)
{
	RCC_All_Disable ();

	if (((*(vu32*) appxaddr) & 0x2FFE0000) == 0x20000000)	//检查栈顶地址是否合法.
	{
		jump2app = (iapfun) *(vu32*) (appxaddr + 4);	//用户代码区第二个字为程序开始地址(复位地址)
		//MSR_MSP (*(vu32*) appxaddr);			//初始化APP堆栈指针(用户代码区的第一个字用于存放栈顶地址)
		jump2app ();									//跳转到APP.
	}
}

/***********************************************************************
 * 检查 固件 CRC是否正确
 * 0：正确
 * 1：错误
 ***********************************************************************/
uint8_t IAP_check_firmware (void)
{
	if( 0==App1_sta.OK )
	{
		return 1;
	}

	if( App1_sta.Size == 0 )
	{
		return 1;
	}

	if( App1_sta.Size >= 50*1024 )
	{
		return 1;
	}

	// 校验固件CRC
	uint16_t crc = CRC16_Modbus ((uint8_t*)FLASH_APP1_ADDR, App1_sta.Size);
	if( App1_sta.crc != crc )
	{
		return 2;
	}

	return 0;
}

/***********************************************************************
 * 关闭所有RCC设备
 ***********************************************************************/
void RCC_All_Disable (void)
{
	USART_ITConfig(USART1, USART_IT_RXNE, DISABLE);				// 开启中断
    USART_Cmd(USART1, DISABLE);                    				// 使能串口 
	
	USART_ITConfig(USART3, USART_IT_RXNE, DISABLE);				// 开启中断
    USART_Cmd(USART3, DISABLE);                    				// 使能串口 

	TIM_ITConfig(TIM2, TIM_IT_Update, DISABLE); 		//使能指定的TIM2中断,允许更新中断
	TIM_Cmd(TIM2, DISABLE);  //使能TIMx外设

	TIM_ITConfig(TIM3, TIM_IT_Update, DISABLE); 		//使能指定的TIM2中断,允许更新中断
	TIM_Cmd(TIM3, DISABLE);  //使能TIMx外设
}
