#ifndef __USART_H
#define __USART_H

#include "sys.h" 

/* 串口 1 全局变量 */
extern void (*UART1_rec_hook)(u8);
extern void (*UART3_rec_hook)(u8);

void UART1_init(u32 bound);			//串口1初始化
void UART3_init(u32 bound);			//串口3初始化

void USART_Send_Byte(USART_TypeDef* USARTx, u8 Data);
void UART_SendString(USART_TypeDef* USARTx, u8 *dat);

void Debug_SendString(u8 *dat);
void Debug_SendNum(u8 Width, u32 v);
void Debug_SendDec(u32 v);
void Debug_SendHex(u8 Width, u32 v);


#endif


