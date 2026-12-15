#ifndef __OLED_H__
#define __OLED_H__

#include "sys.h"

/* IO定义 */
#define SDA_Port	GPIOB
#define SDA_Pin		GPIO_Pin_2

#define SCL_Port	GPIOB
#define SCL_Pin		GPIO_Pin_1

/* IO操作 */
#define	SCL_1()	GPIO_SetBits  (SCL_Port, SCL_Pin)
#define	SCL_0()	GPIO_ResetBits(SCL_Port, SCL_Pin)

#define	SDA_1()	GPIO_SetBits  (SDA_Port, SDA_Pin)
#define	SDA_0()	GPIO_ResetBits(SDA_Port, SDA_Pin)

/* 硬件层 */
void IIC_Start(void);
void IIC_Stop(void);
void Write_IIC_Byte(unsigned char IIC_Byte);

void LCD_WrDat(unsigned char dat);
void LCD_WrCmd(unsigned char cmd);
void LCD_Set_Address(unsigned char x, unsigned char y);

/* 应用层 */
void LCD_Init(void);
void LCD_Clrear(unsigned char dat);
void LCD_8Pic(unsigned char x,unsigned char y,unsigned char width,unsigned char ch[]);
void LCD_GBK16(unsigned int x, unsigned int y, unsigned char *s);
void LCD_P6x8Str(unsigned char x, unsigned char y, unsigned char ch[]);
void LCD_16Pic(unsigned char x,unsigned char y,unsigned char width,unsigned char dat[]);
void LCD_AllPic(unsigned char dat[]);

unsigned char HowMuchWidth(unsigned long Num);
void LCD_IntNum   (unsigned char x, unsigned char y, unsigned char Width, unsigned long v);
void LCD_IntNum6x8(unsigned char x, unsigned char y, unsigned char Width, unsigned long v);

#endif

