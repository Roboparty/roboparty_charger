/**********************************************************************************
* 串口 驱动
*
* 串口 1
*	TX 		（已校验）
*	RX中断 	（已校验）
*
* 串口 3
*	TX 		（已校验）
*	RX中断 	（已校验）
*
*
* 作者：星希望
* 日期：2015年8月7日
***********************************************************************************/
#include "sys.h"
#include "usart.h"

void UART_rec_hook_NULL (uint8_t dat)
{
}

/*串口 1 全局变量*/
void (*UART1_rec_hook)(uint8_t) = UART_rec_hook_NULL;
void (*UART3_rec_hook)(uint8_t) = UART_rec_hook_NULL;

/************************************************* 串口1 ********************************************************/
/*************************************************************
* 串口1初始化
*************************************************************/
void UART1_init(u32 bound)
{
    //GPIO端口设置
    GPIO_InitTypeDef GPIO_InitStructure;
	USART_InitTypeDef USART_InitStructure;
	NVIC_InitTypeDef NVIC_InitStructure;
		
	RCC_APB2PeriphClockCmd(RCC_APB2Periph_USART1 | RCC_APB2Periph_GPIOA, ENABLE);	//使能USART1，GPIOA时钟
	
     //USART1_TX   PA.9
    GPIO_InitStructure.GPIO_Pin = GPIO_Pin_9; 					//pin
    GPIO_InitStructure.GPIO_Speed = GPIO_Speed_50MHz;
    GPIO_InitStructure.GPIO_Mode = GPIO_Mode_AF_PP;				//复用推挽输出
    GPIO_Init(GPIOA, &GPIO_InitStructure);
   
    //USART1_RX	  PA.10
    GPIO_InitStructure.GPIO_Pin = GPIO_Pin_10;
    GPIO_InitStructure.GPIO_Mode = GPIO_Mode_IPU;				// 输入上拉
    GPIO_Init(GPIOA, &GPIO_InitStructure);  

	//Usart1 NVIC 配置
    NVIC_InitStructure.NVIC_IRQChannel = USART1_IRQn;
	NVIC_InitStructure.NVIC_IRQChannelPreemptionPriority=3 ;	// 抢占优先级3
	NVIC_InitStructure.NVIC_IRQChannelSubPriority = 3;			// 子优先级3
	NVIC_InitStructure.NVIC_IRQChannelCmd = ENABLE;				// IRQ通道使能
	NVIC_Init(&NVIC_InitStructure);								// 根据指定的参数初始化VIC寄存器

	//USART 初始化设置
	USART_InitStructure.USART_BaudRate = bound;//
	USART_InitStructure.USART_WordLength = USART_WordLength_8b;	// 字长为8位数据格式
	USART_InitStructure.USART_StopBits = USART_StopBits_1;		// 一个停止位
	USART_InitStructure.USART_Parity = USART_Parity_No;			// 无奇偶校验位
	USART_InitStructure.USART_HardwareFlowControl = USART_HardwareFlowControl_None;//无硬件数据流控制
	USART_InitStructure.USART_Mode = USART_Mode_Rx | USART_Mode_Tx;	//收发模式

    USART_Init(USART1, &USART_InitStructure); 					// 初始化串口
    USART_ITConfig(USART1, USART_IT_RXNE, ENABLE);				// 开启中断
    USART_Cmd(USART1, ENABLE);                    				// 使能串口 
}

//串口1中断服务程序
void USART1_IRQHandler(void)                	
{
	if(USART_GetITStatus(USART1, USART_IT_RXNE) != RESET)  	//接收中断
	{
		USART_ClearITPendingBit(USART1, USART_IT_RXNE);		//清中断标志位
		
		// 以下为用户代码
		UART1_rec_hook(USART1->DR);
     }
}

/************************************************* 串口1 ********************************************************/
/*************************************************************
* 串口3初始化
*************************************************************/
void UART3_init(u32 bound)
{
    //GPIO端口设置
    GPIO_InitTypeDef GPIO_InitStructure;
	USART_InitTypeDef USART_InitStructure;
	NVIC_InitTypeDef NVIC_InitStructure;
		
	RCC_APB1PeriphClockCmd(RCC_APB1Periph_USART3, ENABLE);	//使能USART时钟
	RCC_APB2PeriphClockCmd(RCC_APB2Periph_GPIOB , ENABLE);	//使能GPIOA时钟
	
     //USART3_TX   PB10
    GPIO_InitStructure.GPIO_Pin = GPIO_Pin_10; 					//pin
    GPIO_InitStructure.GPIO_Speed = GPIO_Speed_50MHz;
    GPIO_InitStructure.GPIO_Mode = GPIO_Mode_AF_PP;				//复用推挽输出
    GPIO_Init(GPIOB, &GPIO_InitStructure);
   
    //USART3_RX	  PB11
    GPIO_InitStructure.GPIO_Pin = GPIO_Pin_11;
    GPIO_InitStructure.GPIO_Mode = GPIO_Mode_IPU;				// 输入上拉
    GPIO_Init(GPIOB, &GPIO_InitStructure);  

	//USART3 NVIC 配置
    NVIC_InitStructure.NVIC_IRQChannel = USART3_IRQn;
	NVIC_InitStructure.NVIC_IRQChannelPreemptionPriority=3 ;	// 抢占优先级3
	NVIC_InitStructure.NVIC_IRQChannelSubPriority = 3;			// 子优先级3
	NVIC_InitStructure.NVIC_IRQChannelCmd = ENABLE;				// IRQ通道使能
	NVIC_Init(&NVIC_InitStructure);								// 根据指定的参数初始化VIC寄存器

	//USART 初始化设置
	USART_InitStructure.USART_BaudRate = bound;//
	USART_InitStructure.USART_WordLength = USART_WordLength_8b;	// 字长为8位数据格式
	USART_InitStructure.USART_StopBits = USART_StopBits_1;		// 一个停止位
	USART_InitStructure.USART_Parity = USART_Parity_No;			// 无奇偶校验位
	USART_InitStructure.USART_HardwareFlowControl = USART_HardwareFlowControl_None;//无硬件数据流控制
	USART_InitStructure.USART_Mode = USART_Mode_Rx | USART_Mode_Tx;	//收发模式

    USART_Init(USART3, &USART_InitStructure); 					// 初始化串口
    USART_ITConfig(USART3, USART_IT_RXNE, ENABLE);				// 开启中断
    USART_Cmd(USART3, ENABLE);                    				// 使能串口 
}

//串口3中断服务程序
void USART3_IRQHandler(void)                	
{
	if(USART_GetITStatus(USART3, USART_IT_RXNE) != RESET)  	//接收中断
	{
		USART_ClearITPendingBit(USART3, USART_IT_RXNE);		//清中断标志位
		
		// 以下为用户代码
		UART3_rec_hook(USART3->DR);
     }
}

/****************************************************************************
* 串口发送一字节
*****************************************************************************/
void USART_Send_Byte(USART_TypeDef* USARTx, uint8_t Data)
{
	/* Transmit Data */
	while((USARTx->SR&0X40)==0);	//到发送完毕
	USARTx->DR = (Data);
}

/****************************************************************************
* 串口发送字符串
*****************************************************************************/
void UART_SendString(USART_TypeDef* USARTx, uint8_t *dat)
{
	while(*dat != 0)
	{
	 	USART_Send_Byte(USARTx, *dat);
		dat++;
	}
}

void Debug_SendString(uint8_t *dat)
{
	UART_SendString(USART3, dat);
}

/************************************************************************************
* 发送数字
* 参数：x，y - 坐标
*		Width- 宽度（有几位数）
*		v	 - 数字
* 说明：右对齐
*************************************************************************************/
void Debug_SendNum(uint8_t Width, u32 v)
{
	uint8_t a[11];
	uint8_t *p;
	
	// 数位分解
	a[10]= 0;
	a[9] = v    % 10 + '0';
	a[8] = v /10 % 10 + '0';
	a[7] = v /100 % 10 + '0';
	a[6] = v /1000 % 10 + '0';
	a[5] = v /10000 % 10 + '0';
	a[4] = v /100000 % 10 + '0';
	a[3] = v /1000000 % 10 + '0';
	a[2] = v /10000000 % 10 + '0';
	a[1] = v /100000000 % 10 + '0';
	a[0] = v /1000000000 % 10 + '0';
	
	p = &a[10-Width];

	// 显示
	Debug_SendString(p);
}

/************************************************************************************
* 发送十进制数字（不补零）
*************************************************************************************/
void Debug_SendDec(u32 v)
{
	uint8_t a[12];
	uint8_t n = 0;
	uint8_t i;

	do
	{
		a[n++] = v % 10 + '0';
		v = v / 10;
	}while(v != 0);

	for(i=n; i>0; i--)
	{
		USART_Send_Byte(USART3, a[i-1]);
	}
}

/************************************************************************************
* 发送十六进制数字（大写，固定宽度，右对齐，Width 1~8）
*************************************************************************************/
void Debug_SendHex(u8 Width, u32 v)
{
	const uint8_t hex[] = "0123456789ABCDEF";
	u8 i;

	if(Width > 8)  Width = 8;
	if(Width == 0) Width = 1;

	for(i=Width; i>0; i--)
	{
		USART_Send_Byte(USART3, hex[(v >> ((i-1)*4)) & 0x0F]);
	}
}
