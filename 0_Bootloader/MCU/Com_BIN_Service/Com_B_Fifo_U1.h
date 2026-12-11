/**********************************************************
* 文件：FIFOQUEUE.h
**********************************************************/
#ifndef __Com_B_Fifo_U1_H__
#define __Com_B_Fifo_U1_H__

#include "stdint.h"

#define Com_B_Fifo_U1_Size      (3000) //fifo队列的大小
#define Com_B_Fifo_U1_Full      0  //fifo满置0
#define Com_B_Fifo_U1_Empty     1  //FIFO空置1
#define Com_B_Fifo_U1_OperateOk 2  //队列操作完成 赋值为2
#define Com_B_Fifo_U1_busy      3  //队列操作

typedef struct
{
	uint8_t  busy;
	uint16_t front;     	// 队列头
    uint16_t rear;      	// 队列尾
    uint16_t count;     	// 队列计数
    uint8_t dat[Com_B_Fifo_U1_Size];
} Com_B_Fifo_U1_t;

extern void    Com_B_Fifo_U1_Init(Com_B_Fifo_U1_t *Queue);//Queue Initalize
extern uint8_t Com_B_Fifo_U1_In  (Com_B_Fifo_U1_t *Queue, uint8_t sdat);// Queue In
extern uint8_t Com_B_Fifo_U1_Out (Com_B_Fifo_U1_t *Queue, uint8_t *sdat);// Queue Out

#endif

