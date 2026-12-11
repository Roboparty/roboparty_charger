

# 简介
	萝博派对USB Type-C PD 电池充电器，最大功率140W  
	RoboParty USB Type-C PD charge to battery. Up to 140W max.

# 硬件
### MCU: STM32F103C8T6  
	Core : ARM Cortex®-M3  
	Freq : 72 MHz  
	Flash: 64 KByte  
	RAM  : 20 KByte  
	
### USART
	USART3 : 115200 : printf 调试, CH343 USB to UART  
	USART1 : 115200 : 485通信  
	
### 电压采样  
	电源电压 ： PA2  
	电池电压 ： PA1  

### 电流检测  
	PA0 ：  
	PA3 ：  
	
### 红外光电检测  
	接收 : PB6  
	发射 : PB7  

### 按键  
	GPIO : PA5  
	
### 指示灯  
	R : PA7  
	G : PB0  
	B : PA6  
	
### 温度传感器 & PD协议芯片CH224  
	SCL : PB8  
	SDA : PB9  

### 外挂Flash存储器 W25Q128  
	CS   : PB12  
	CLK  : PB13  
	MISO : PB14  
	MOSI : PB15  
	
### OLED12864显示屏  
	SCL : PB1  
	SDA : PB2  

### 有源蜂鸣器
	GPIO : PA4  

### 升压芯片使能控制  
	GPIO : PB3  

### 输出到电池的MOS管控制，二级滤波与防打火  
	GPIO : 
  
### 风扇
	GPIO : PA8  



# 软件
	裸机（No OS）  

# 参与成员
