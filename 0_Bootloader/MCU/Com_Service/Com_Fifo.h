/**********************************************************
* 文件：FIFOQUEUE.h
**********************************************************/
#ifndef __Com_Fifo_H__
#define __Com_Fifo_H__

#include "stdint.h"

#define Com_FIFO_Size      64 //fifo队列的大小
#define Com_FIFO_Full      0  //fifo满置0
#define Com_FIFO_Empty     1  //FIFO空置1
#define Com_FIFO_OperateOk 2  //队列操作完成 赋值为2
#define Com_FIFO_busy      3  //队列操作

typedef struct Com_Fifo_t
{
	uint8_t  busy;
	uint16_t front;     	// 队列头
    uint16_t rear;      	// 队列尾
    uint16_t count;     	// 队列计数
    uint8_t dat[Com_FIFO_Size];
} Com_Fifo_t;

extern void    Com_FIFO_Init(Com_Fifo_t *Queue);//Queue Initalize
extern uint8_t Com_FIFO_In (Com_Fifo_t *Queue, uint8_t sdat);// Queue In
extern uint8_t Com_FIFO_Out(Com_Fifo_t *Queue, uint8_t *sdat);// Queue Out

#endif

