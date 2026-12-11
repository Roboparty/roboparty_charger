/****************************************************************************	
* BootLoader 参数
*
* 作者：星希望
* 日期：2019年3月7日
*****************************************************************************/
#include "BootLoader_Param.h"
#include "usart.h"


BootLoader_str BootLoader_Param;

#define BootLoader_Version				202003280

/****************************************************************************	
* BootLoader 加载默认参数
*****************************************************************************/	
u8 BootLoader_Param_default()
{	
	U1_SendString("Load the default Parameter!\r\n");
				
	/* 载入默认参数 */
	BootLoader_Param.SizeParameter    = sizeof BootLoader_Param;	// 参数结构体大小
	BootLoader_Param.ParameterWritten = BootLoader_Version; 		// 如果参数未被写入过（刚刷机），则写入默认参数
		
	
	/* 写入 */
	BootLoader_Param_Write();
	return 0;
}

/****************************************************************************
* BootLoader 参数 初始化
*****************************************************************************/
void BootLoader_Param_init()
{
	u16 size_param;
	
	FLASH_SetLatency(FLASH_ACR_LATENCY_2);
	
	/* 读取新参数 */
	BootLoader_Param_Read();
	
	/* 如果参数未被写入过（刚刷机），则写入默认参数 */
	size_param = sizeof BootLoader_Param;
	if(BootLoader_Param.ParameterWritten != BootLoader_Version || size_param!=BootLoader_Param.SizeParameter)									
	{																			
		BootLoader_Param_default();												
	}
																					
	BootLoader_Param_Print();													
}

/****************************************************************************
* 打印 BootLoader 参数
*****************************************************************************/
void BootLoader_Param_Print()
{
	U1_SendString("	-- Param --\r\n");
	
	U1_SendString("ParameterWritten:	");	U1_SendNum(9, BootLoader_Param.ParameterWritten );	U1_SendString("\r\n");
	U1_SendString("ParamSize:		");	U1_SendNum(3, sizeof BootLoader_Param );	U1_SendString(" Byte\r\n");
}

/****************************************************************************
* BootLoader 读取参数
*****************************************************************************/
void BootLoader_Param_Read()
{
	U1_SendString("BootLoader Param Reading...\r\n");
	STMFLASH_Read (FLASH_BootLoader_Parameter_ADDR, (u16*)&BootLoader_Param, sizeof(BootLoader_Param) );
}

/****************************************************************************
* BootLoader 保存参数
*****************************************************************************/
void BootLoader_Param_Write()
{
	U1_SendString("BootLoader Param Writeing...\r\n");
	STMFLASH_Write(FLASH_BootLoader_Parameter_ADDR, (u16*)&BootLoader_Param, sizeof(BootLoader_Param) );
}








