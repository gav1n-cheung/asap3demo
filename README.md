# ASAP3 Demo

这是一个使用ASAP3协议与标定软件如INCA之间通讯的Demo。为提高鲁棒性该Demo设计为CA(Clean Architecture)，其中的UI层推荐使用Prism以完成MVVM结构。

## 架构

### Domain

```plantuml
@startuml

title Core.Domain

'======================================
'==========Domain Interfaces===========
'======================================

enum MessageStatusEnum{
    LastCommandSuccess = 1
    ShouldReInit = 2
    MeasurementTableHasChanged = 3
    McIsSimulation = 4
    LastCommandInvaild = 5
    LastCommandError = 6
    LastCommandHasReviced = 7
    LastCommandIsRepeated = 8
    Unknown = 255
}

struct Status(MessageStatusEnum){
    +Status FromRaw(byte[])
    +ushort ToRaw(Status)
}

interface IMessageParser{
    +IAsap3MessageMc ParseMcMessage(ReadOnlySpan<byte>)
    +byte[] ParseAuSyCommand(IAsap3CommandAuSy)
}

enum CommandEnum{
    Init = 2
    Identify = 20
    SelectA2lFile = 3
    SwitchOnline = 4
    SetOnlineAcquireList = 12
    GetParameter = 14
    SetParameter = 15
    GetOnlineData = 19
}

struct Command(CommandEunm){
    +ReadOnlySpan<byte> ToByteRaw(Command)
    +ushort ToWordRaw(Command)
}

interface IAsap3Message{
    #Length : ushort
    #CheckSum : ushort
}

interface IAsap3CommandAusy{
    #Command : Command
    #Parameter : byte[]
}

interface IAsap3MessageMc{
    #Status : Status
    #Data : byte[]
    +bool CheckNotify()
    +bool CheckExecuteResult()
}

IAsap3Message <|-- IAsap3CommandAusy
IAsap3Message <|-- IAsap3MessageMc


interface IAsap3Protocol{
    #IsConnected : bool
    #MessageReceived : EventHandler<IAsap3Message>
    +Task<bool> ConnectAsync(IPEndPoint host)
    +Task<bool> DisconnectAsync()
    +Task<bool> SendMessageAsync(byte[],CancellationToken)
    +Task<bool> ReceiveMessageAsync(CancellationToken)
}
```

## 用户用例

一个ASAP3通讯的流程应该是这样的:

1. MC(Measurement and Calibration)系统开启ASAP3服务器，AuSy(Auto System)作为客户端连接该服务器。
2. AuSy向MC系统发送指令(Command)
3. MC系统返回知会消息(Message)
4. 待MC系统处理完毕该Command返回处理结果

针对这四个步骤，有以下行为(以TCPIP为例)

1. AuSy需要通过socket连接服务器，则需要处理连接、断开连接、重连、超时等业务场景
2. AuSy需要组织用户行为为协议规定的Command并发送
3. AuSy需要接收MC系统的知会Message以确定Command已经发送成功
4. AuSy需要接收MC系统的结果Message并将其包装为DTO

针对这四个设计，有以下设计

1. IAsap3Protocol规定连接行为
2. IAsap3CommandAuSy用于收集用户行为转换为协议规定报文，通过IAsap3Protocol的行为发送
3. IAsap3MessageMc用于接收MC系统发送的知会报文并将其转换为Message，检查知会状态
4. IAsap3MessageMc用于接收MC系统发送的结果报文将其转换为Message，后封装为DTO

则这些接口有以下的行为和属性

1. IAsap3Protocal->Connect(),DisConnect(),SendMessage(),ReviceMessage()
2. IMessagePaser->ParseMcMessage(),ParseAuSyCommand()
3. IAsap3CommandAusy->Command+Parameter
4. IAsap3MessageMc->Status+Data

其中Command和Status是值类型，用于直接比较和迭代器