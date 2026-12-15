/********************************************************************
*  OLED屏测试程序-8051 
*
*	调用方法：
*		LCD_Init();  //	OLED 初始化
*		LCD_Clrear (0x00);  // 全屏填充 0x00
*		LCD_GBK16(0, 2, "1.锄禾日当午，\r2.汗滴禾下土。\r3.谁知盘中餐，");
*		LCD_P6x8Str (0,4,"OLED"); // 显示6*8  字符串
*		= HowMuchWidth(Num);// 获取某数有几位
*		LCD_IntNum(x, y, HowMuchWidth(v), v); // 显示数字
*		LCD_16Pic(unsigned char x,unsigned char y,unsigned char width,unsigned char dat[]);//16像素高度图片
*		LCD_8Pic(unsigned char x,unsigned char y,unsigned char width,unsigned char ch[]);//8像素高度图片
*		LCD_AllPic(unsigned char dat[]);//全局图像显示
*
* 说明：图像取模：纵向取模，字节倒序
*
* 作者：星希望（已校验）
* 日期：2015年7月2日
**********************************************************************/
#include "OLED.h"
#include "stm32f10x_gpio.h"
#include "LCD_FONT.h"
#include "delay.h"


#define	Brightness	0xCF 
#define X_WIDTH 	128
#define Y_WIDTH 	64


/***********************************
* OLED初始化
************************************/
void LCD_Init(void)
{
	GPIO_InitTypeDef  GPIO_InitStructure;

	RCC_APB2PeriphClockCmd(RCC_APB2Periph_GPIOB, ENABLE);	 //使能PB,PE端口时钟
	
	GPIO_InitStructure.GPIO_Pin = SDA_Pin | SCL_Pin;				//端口
	GPIO_InitStructure.GPIO_Mode = GPIO_Mode_Out_PP; 	//输出
	GPIO_InitStructure.GPIO_Speed = GPIO_Speed_50MHz;	//IO口速度
	GPIO_Init(SDA_Port, &GPIO_InitStructure);			//根据设定参数初始化
	
	delay_ms(50);//初始化之前的延时很重要！
	LCD_WrCmd(0xae);//--turn off LCD panel
	LCD_WrCmd(0x00);//---set low column address
	LCD_WrCmd(0x10);//---set high column address
	LCD_WrCmd(0x40);//--set start line address  Set Mapping RAM Display Start Line (0x00~0x3F)
	LCD_WrCmd(0x81);//--set contrast control register
	LCD_WrCmd(Brightness); // Set SEG Output Current Brightness
	LCD_WrCmd(0xa1);//--Set SEG/Column Mapping     0xa0左右反置 0xa1正常
	LCD_WrCmd(0xc8);//Set COM/Row Scan Direction   0xc0上下反置 0xc8正常
	LCD_WrCmd(0xa6);//--set normal display
	LCD_WrCmd(0xa8);//--set multiplex ratio(1 to 64)
	LCD_WrCmd(0x3f);//--1/64 duty
	LCD_WrCmd(0xd3);//-set display offset	Shift Mapping RAM Counter (0x00~0x3F)
	LCD_WrCmd(0x00);//-not offset
	LCD_WrCmd(0xd5);//--set display clock divide ratio/oscillator frequency
	LCD_WrCmd(0x80);//--set divide ratio, Set Clock as 100 Frames/Sec
	LCD_WrCmd(0xd9);//--set pre-charge period
	LCD_WrCmd(0xf1);//Set Pre-Charge as 15 Clocks & Discharge as 1 Clock
	LCD_WrCmd(0xda);//--set com pins hardware configuration
	LCD_WrCmd(0x12);
	LCD_WrCmd(0xdb);//--set vcomh
	LCD_WrCmd(0x40);//Set VCOM Deselect Level
	LCD_WrCmd(0x20);//-Set Page Addressing Mode (0x00/0x01/0x02)
	LCD_WrCmd(0x02);//
	LCD_WrCmd(0x8d);//--set Charge Pump enable/disable
	LCD_WrCmd(0x14);//--set(0x10) disable
	LCD_WrCmd(0xa4);// Disable Entire Display On (0xa4/0xa5)
	LCD_WrCmd(0xa6);// Disable Inverse Display On (0xa6/a7) 
	LCD_WrCmd(0xaf);//--turn on LCD panel
	LCD_Clrear(0x00); //初始清屏
	LCD_Set_Address(0, 0);
}

/**********************************************
* IIC Start
**********************************************/
void IIC_Start(void)
{
	SCL_1();		
	SDA_1();
	delay_us(1);
	SDA_0();
	SCL_0();
	delay_us(1);
}

/**********************************************
* IIC Stop
**********************************************/
void IIC_Stop(void)
{
	SCL_0();
	SDA_0();
	delay_us(1);
	SCL_1();
	SDA_1();
	delay_us(1);
}

//产生ACK应答
void IIC_Ack(void)
{
	SCL_0();
	SDA_0();
	delay_us(1);
	SCL_1();
	delay_us(1);
	SCL_0();
}

//不产生ACK应答		    
void IIC_NAck(void)
{
	SCL_0();
	SDA_1();
	delay_us(1);
	SCL_1();
	delay_us(1);
	SCL_0();
}

/*
*   返回1--应答出错
*   放回0--应答正确
*/
u8 IIC_Wait_Ask(void)
{
    SCL_1();
    delay_us(1);
	// 读取
    SCL_0();
    delay_us(1);
    return 0;
}

/**********************************************
* 通过I2C总线写一个字节
**********************************************/
void Write_IIC_Byte(unsigned char IIC_Byte)
{
	unsigned char i;
	SCL_0();
	for(i=0; i<8; i++)
	{
		if(IIC_Byte & 0x80)
			SDA_1();
		else
			SDA_0();
		SCL_1();
// 		delay_us(1);
		SCL_0();
// 		delay_us(1);
		IIC_Byte<<=1;
	}
}

/************************************
* OLED写数据
*************************************/ 
void LCD_WrDat(unsigned char IIC_Data)
{
	IIC_Start();
	Write_IIC_Byte(0x78);
	IIC_Wait_Ask();
	Write_IIC_Byte(0x40);			//write data
	IIC_Wait_Ask();
	Write_IIC_Byte(IIC_Data);
	IIC_Wait_Ask();
	IIC_Stop();
}

/************************************
* OLED写命令
*************************************/
void LCD_WrCmd(unsigned char IIC_Command)
{
	IIC_Start();
	Write_IIC_Byte(0x78);            //Slave address,SA0=0
	IIC_Wait_Ask();
	Write_IIC_Byte(0x00);			//write command
	IIC_Wait_Ask();
	Write_IIC_Byte(IIC_Command);
	IIC_Wait_Ask();
	IIC_Stop();
}

/*****************************************************************************
* LCD 设置起始坐标
*****************************************************************************/
void LCD_Set_Address(unsigned char x, unsigned char y)
{ 
	LCD_WrCmd(0xb0+y);
	LCD_WrCmd(((x&0xf0)>>4)|0x10);
	LCD_WrCmd((x&0x0f)|0x00); 
}

/*********************************************************************************
* 函数名：LCD_P6x8Str(unsigned char x,unsigned char y,unsigned char *p)
* 功能描述：写入一组标准ASCII字符串
* 参数：显示的位置（x,y），y为页范围0～7，要显示的字符串
* 返回：无
*********************************************************************************/
void LCD_P6x8Str(unsigned char x, unsigned char y, unsigned char ch[])
{
	unsigned char c=0,i=0,j=0;      
	while (ch[j]!='\0')
	{    
		c =ch[j]-32;
		if(x>126 || c==13)	// 下一行
		{x=0;y++;}

		LCD_Set_Address(x,y);    
		for(i=0;i<6;i++)     
			LCD_WrDat(F6x8[c][i]);  
		x+=6;
		j++;
	}
}

/*************************************************************************************
* 显示汉字 及 8x16 ascii码
* 坐标x，坐标y，内容
* 查找 hz16[] 结构体数组
*************************************************************************************/
void LCD_GBK16(unsigned int x, unsigned int y, unsigned char *s)
{
	unsigned char j;
	unsigned short k,x0;
	x0=x;

	while(*s) 
	{	
		if((*s) < 128) // ASC段
		{
			k = *s;
			if (k==13) //回车
			{
				x = x0;
				y += 2;
			}
			else 
			{
				if (k>32)	k-=32; //从有效字符开始编码，避开前面的非字符区
				else		k=0;

				LCD_Set_Address(x, y);
				for(j=0; j<8; j++) 
				{
					LCD_WrDat(F8x16[k*16+j]);	
				}
				LCD_Set_Address(x, y+1);
				for(j=0; j<8; j++) 
				{
					LCD_WrDat(F8x16[k*16+j+8]);
				}
				x += 8;
			}
			s++;
		}
//		else 	// 汉字段
//		{
//			for(k=0; k<hz16_num; k++) 
//			{
//				if( (hz16[k].Index[0]==*(s)) && (hz16[k].Index[1]==*(s+1)) )
//				{ 
//					LCD_Set_Address(x, y);
//					for(j=0; j<16; j++)	//高8位 
//					{
//						LCD_WrDat(hz16[k].Msk[j]);
//					}
//					LCD_Set_Address(x, y+1);
//					for(j=0; j<16; j++)	//低8位
//					{
//						LCD_WrDat(hz16[k].Msk[j+16]);
//					}
//					break;
//				}
//			}
//			if( k==hz16_num )// 没有找到该汉字
//			{
//				LCD_Set_Address(x, y);
//				for(j=0; j<16; j++)	//高8位 
//				{
//					LCD_WrDat(UnknowFont[j]);
//				}
//				LCD_Set_Address(x, y+1);
//				for(j=0; j<16; j++)	//低8位
//				{
//					LCD_WrDat(UnknowFont[j+16]);
//				}	
//			}
//			s += 2;
//			x += 16;
//		}
		if(x>120) {x=0; y+=2;} 
	}	
}

/*********************************************************************************
* 函数名：LCD_8Pic(unsigned char x,unsigned char y,unsigned char *p)
* 功能描述：写入一组高度为8像素的图标
* 参数：显示的位置（x,y），y为页范围0～7，
* 返回：无
*********************************************************************************/
void LCD_8Pic(unsigned char x,unsigned char y,unsigned char width,unsigned char ch[])
{
	unsigned char j=0;
	
	LCD_Set_Address(x, y);      
	while (width)
	{         
		LCD_WrDat(ch[j]);  
		j++;
		width--;
	}
}

/*********************************************************************************
* 函数名：LCD_16Pic(unsigned char x,unsigned char y,unsigned char *p)
* 参数：x,y		 显示的位置，y为页范围0～7，
* 		width    图标宽度
* 		dat[]    图像数据
*********************************************************************************/
void LCD_16Pic(unsigned char x,unsigned char y,unsigned char width,unsigned char dat[])
{
	unsigned char i=0;
  	LCD_Set_Address(x, y);
  	for(i = 0;i < width;i++)               
  	{
  		LCD_WrDat(dat[i]);	
  	}      
  	LCD_Set_Address(x, y + 1); 
  	for(i = 0;i < width;i++)          
  	{
  		LCD_WrDat(dat[i+width]);
  	} 	  	
}

/*********************************************************************************
* 全屏图像显示
*********************************************************************************/
void LCD_AllPic(unsigned char dat[])
{
	unsigned char y, x;
	for(y=0; y<8; y++)
	{	
		LCD_Set_Address(0, y);
		for(x=0; x<128; x++)
		{
		 	LCD_WrDat(dat[y*128+x]);	
		}
	}
}

/*****************************************************************************
* LCD 全屏填充
*****************************************************************************/ 
void LCD_Clrear(unsigned char dat)
{
	unsigned char y, x;
	
	for(y=0; y<8; y++)
	{
		LCD_WrCmd(0xb0+y);
		LCD_WrCmd(0x01);
		LCD_WrCmd(0x10);
		for(x=0;x<X_WIDTH;x++)
			LCD_WrDat(dat);
	}
}
/************************************************************************************
* 计算某数有几位
************************************************************************************/
unsigned char HowMuchWidth(unsigned long Num)
{
	unsigned char cnt=0;
	while(Num)
	{
		Num /= 10;
		cnt++;
	}
	return cnt;
}
/************************************************************************************
* 显示数字
* 参数：x，y - 坐标
*		Width- 宽度（有几位数）
*		v	 - 数字
* 说明：右对齐
*************************************************************************************/
void LCD_IntNum(unsigned char x, unsigned char y, unsigned char Width, unsigned long v)
{
	unsigned char a[11];
	unsigned char *p;
	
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
	LCD_GBK16(x, y, p); // 显示 8*16  字符串
}

/************************************************************************************
* 显示数字
* 参数：x，y - 坐标
*		Width- 宽度（有几位数）
*		v	 - 数字
* 说明：右对齐
*************************************************************************************/
void LCD_IntNum6x8(unsigned char x, unsigned char y, unsigned char Width, unsigned long v)
{
	unsigned char a[11];
	unsigned char *p;
	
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
	LCD_P6x8Str(x, y, p); // 显示 8*16  字符串
}
