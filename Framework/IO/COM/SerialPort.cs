using System;
using System.Threading;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

namespace F.IO.COM
{
    public class ConnectionEventArgs : EventArgs
    {

        private SerialPort.SerialCommPort m_Port;

        public SerialPort.SerialCommPort Port
        {
            get
            {
                return m_Port;
            }
        }

        public ConnectionEventArgs(SerialPort.SerialCommPort port)
        {
            m_Port = port;
        }

    } // class ConnectionEventArgs

    public delegate void ConnectionEventHandler(object sender, ConnectionEventArgs e);


    public class DataEventArgs : EventArgs
    {

        private byte[] m_Buffer;

        public byte[] Buffer
        {
            get
            {
                return m_Buffer;
            }
        }

        public DataEventArgs(byte[] bufferArray)
        {
            m_Buffer = bufferArray;
        }

    } // class DataEventArgs


    public delegate void DataEventHandler(object sender, DataEventArgs e);

    public class LineStatusEventArgs : EventArgs
    {

        private ulong m_LineStatus;

        public ulong LineStatus
        {
            get
            {
                return m_LineStatus;
            }
        }

        public LineStatusEventArgs(ulong lineStatus)
        {
            m_LineStatus = lineStatus;
        }

    } // class LineStatusEventArgs


    public delegate void LineStatusEventHandler(object sender, LineStatusEventArgs e);

    public  class SerialPort : Component
    {

        public enum SerialBaudRate
        {
            br000110 = 110,
            br000300 = 300,
            br000600 = 600,
            br001200 = 1200,
            br002400 = 2400,
            br004800 = 4800,
            br009600 = 9600,
            br014400 = 14400,
            br019200 = 19200,
            br038400 = 38400,
            br056000 = 56000,
            br057600 = 57600,
            br115200 = 115200,
            br128000 = 128000,
            br256000 = 256000
        }

        public enum SerialCommPort : byte
        {
            None,
            COM01,
            COM02,
            COM03,
            COM04,
            COM05,
            COM06,
            COM07,
            COM08,
            COM09,
            COM10,
            COM11,
            COM12,
            COM13,
            COM14,
            COM15,
            COM16,
            COM17,
            COM18,
            COM19,
            COM20,
            COM21,
            COM22,
            COM23,
            COM24,
            COM25,
            COM26,
            COM27,
            COM28,
            COM29,
            COM30,
            COM31,
            COM32,
            COM33,
            COM34,
            COM35,
            COM36,
            COM37,
            COM38,
            COM39,
            COM40,
            COM41,
            COM42,
            COM43,
            COM44,
            COM45,
            COM46,
            COM47,
            COM48,
            COM49,
            COM50
        }

        public enum SerialDataWidth : byte
        {
            dw5Bits = 5,
            dw6Bits = 6,
            dw7Bits = 7,
            dw8Bits = 8
        }

        public enum SerialHardwareFlowControl
        {
            hfNone,
            hfRTS,
            hfRTSCTS
        }

        public enum SerialParityBits : byte
        {
            pbNone,
            pbOdd,
            pbEven,
            pbMark,
            pbSpace
        }

        public enum SerialSoftwareFlowControl
        {
            sfNone,
            sfXONXOFF
        }

        public enum SerialStopBits : byte
        {
            sb1Bit,
            sb1_5Bits,
            sb2Bits
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        private struct COMMTIMEOUTS
        {

            public int ReadIntervalTimeout;
            public int ReadTotalTimeoutConstant;
            public int ReadTotalTimeoutMultiplier;
            public int WriteTotalTimeoutConstant;
            public int WriteTotalTimeoutMultiplier;

        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        private struct COMSTAT
        {

            public int cbInQue;
            public int cbOutQue;
            public int fBitFields;

        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        private struct DCB
        {

            public int BaudRate;
            public byte ByteSize;
            public int DCBLength;
            public char EofChar;
            public char ErrorChar;
            public char EvtChar;
            public uint Flags;
            public byte Parity;
            public byte StopBits;
            public short wReserved1;
            public short wReserved2;
            public char XoffChar;
            public short XoffLim;
            public char XonChar;
            public short XonLim;

        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        private struct OVERLAPPED
        {

            public IntPtr hEvent;
            public int Internal;
            public int InternalHigh;
            public int Offset;
            public int OffsetHigh;

        }

        private const uint CLRBREAK = 9U;
        private const uint CLRDTR = 6U;
        private const uint CLRRTS = 4U;
        private const uint dcb_AbortOnError = 16384U;
        private const uint dcb_Binary = 1U;
        private const uint dcb_DsrSensivity = 64U;
        private const uint dcb_DtrControlDisable = 0U;
        private const uint dcb_DtrControlEnable = 16U;
        private const uint dcb_DtrControlHandshake = 32U;
        private const uint dcb_DtrControlMask = 48U;
        private const uint dcb_ErrorChar = 1024U;
        private const uint dcb_InX = 512U;
        private const uint dcb_NullStrip = 2048U;
        private const uint dcb_OutX = 256U;
        private const uint dcb_OutxCtsFlow = 4U;
        private const uint dcb_OutxDsrFlow = 8U;
        private const uint dcb_ParityCheck = 2U;
        private const uint dcb_Reserveds = 4294934528U;
        private const uint dcb_RtsControlDisable = 0U;
        private const uint dcb_RtsControlEnable = 4096U;
        private const uint dcb_RtsControlHandshake = 8192U;
        private const uint dcb_RtsControlMask = 12288U;
        private const uint dcb_RtsControlToggle = 12288U;
        private const uint dcb_TXContinueOnXoff = 128U;
        private const uint GENERIC_READ = 2147483648U;
        private const uint GENERIC_WRITE = 1073741824U;
        private const ulong MS_CTS_ON = 16UL;
        private const ulong MS_DSR_ON = 32UL;
        private const ulong MS_RING_ON = 64UL;
        private const ulong MS_RLSD_ON = 128UL;
        private const uint OPEN_EXISTING = 3U;
        private const int PURGE_RXABORT = 2;
        private const int PURGE_RXCLEAR = 8;
        private const int PURGE_TXABORT = 1;
        private const int PURGE_TXCLEAR = 4;
        private const uint SETBREAK = 8U;
        private const uint SETDTR = 5U;
        private const uint SETRTS = 3U;
        private const uint SETXOFF = 1U;
        private const uint SETXON = 2U;

        private IntPtr comDevice;
        private Container components;
        private Thread comThread;

        private SerialPort.SerialBaudRate m_BaudRate;
        private SerialPort.SerialCommPort m_ConnectedTo;
        private SerialPort.SerialDataWidth m_DataWidth;
        private int m_Delay;
        private bool m_EnableDTROnOpen;
        private bool m_EnableRTSOnOpen;
        private SerialPort.SerialHardwareFlowControl m_HwFlowControl;
        private int m_InputBuffer;
        private bool m_IsReceiving;
        private bool m_IsSending;
        private ulong m_LineStatus;
        private int m_OutputBuffer;
        private SerialPort.SerialParityBits m_ParityBits;
        private SerialPort.SerialCommPort m_Port;
        private ThreadPriority m_Priority;
        private int m_ReadIntervalTimeout;
        private int m_ReadTotalTimeoutConstant;
        private int m_ReadTotalTimeoutMultiplier;
        private bool m_Registered;
        private SerialPort.SerialStopBits m_StopBits;
        private SerialPort.SerialSoftwareFlowControl m_SwFlowControl;
        private int m_WriteTotalTimeoutConstant;
        private int m_WriteTotalTimeoutMultiplier;

        public event ConnectionEventHandler Connected;
        public event ConnectionEventHandler Disconnected;
        public event LineStatusEventHandler LineStatusChanged;
        public event DataEventHandler Received;
        public event DataEventHandler Sent;

        public SerialPort.SerialBaudRate BaudRate
        {
            get
            {
                return m_BaudRate;
            }
            set
            {
                if (m_BaudRate != value)
                {
                    m_BaudRate = value;
                    if (comDevice != IntPtr.Zero)
                        SetDCBState(comDevice);
                }
            }
        }

        public SerialPort.SerialCommPort ConnectedTo
        {
            get
            {
                return m_ConnectedTo;
            }
        }

        public SerialPort.SerialDataWidth DataWidth
        {
            get
            {
                return m_DataWidth;
            }
            set
            {
                if (m_DataWidth != value)
                {
                    if ((m_StopBits == SerialPort.SerialStopBits.sb1_5Bits) && ((value == SerialPort.SerialDataWidth.dw6Bits) || (value == SerialPort.SerialDataWidth.dw7Bits) || (value == SerialPort.SerialDataWidth.dw8Bits)))
                        throw new Exception("Invalid data-width and stop-bits combination.");
                    if ((m_StopBits == SerialPort.SerialStopBits.sb2Bits) && (value == SerialPort.SerialDataWidth.dw5Bits))
                        throw new Exception("Invalid data-width and stop-bits combination.");
                    m_DataWidth = value;
                    if (comDevice != IntPtr.Zero)
                        SetDCBState(comDevice);
                }
            }
        }

        public int Delay
        {
            get
            {
                return m_Delay;
            }
            set
            {
                m_Delay = value;
            }
        }

        public bool EnableDTROnOpen
        {
            get
            {
                return m_EnableDTROnOpen;
            }
            set
            {
                if (m_EnableDTROnOpen != value)
                {
                    m_EnableDTROnOpen = value;
                    if (comDevice != IntPtr.Zero)
                        SetDCBState(comDevice);
                }
            }
        }

        public bool EnableRTSOnOpen
        {
            get
            {
                return m_EnableRTSOnOpen;
            }
            set
            {
                if (m_EnableRTSOnOpen != value)
                {
                    m_EnableRTSOnOpen = value;
                    if (comDevice != IntPtr.Zero)
                        SetDCBState(comDevice);
                }
            }
        }

        public SerialPort.SerialHardwareFlowControl HardwareFlowControl
        {
            get
            {
                return m_HwFlowControl;
            }
            set
            {
                if (m_HwFlowControl != value)
                {
                    m_HwFlowControl = value;
                    if (comDevice != IntPtr.Zero)
                        SetDCBState(comDevice);
                }
            }
        }

        public int InputBuffer
        {
            get
            {
                return m_InputBuffer;
            }
            set
            {
                if (m_InputBuffer != value)
                {
                    m_InputBuffer = value;
                    if (comDevice != IntPtr.Zero)
                        SetBuffers(comDevice, m_InputBuffer, m_OutputBuffer);
                }
            }
        }

        public bool IsReceiving
        {
            get
            {
                return m_IsReceiving;
            }
        }

        public bool IsSending
        {
            get
            {
                return m_IsSending;
            }
        }

        public ulong LineStatus
        {
            get
            {
                return m_LineStatus;
            }
        }

        public int OutputBuffer
        {
            get
            {
                return m_OutputBuffer;
            }
            set
            {
                if (m_OutputBuffer != value)
                {
                    m_OutputBuffer = value;
                    if (comDevice != IntPtr.Zero)
                        SetBuffers(comDevice, m_InputBuffer, m_OutputBuffer);
                }
            }
        }

        public SerialPort.SerialParityBits ParityBits
        {
            get
            {
                return m_ParityBits;
            }
            set
            {
                if (m_ParityBits != value)
                {
                    m_ParityBits = value;
                    if (comDevice != IntPtr.Zero)
                        SetDCBState(comDevice);
                }
            }
        }

        public SerialPort.SerialCommPort Port
        {
            get
            {
                return m_Port;
            }
            set
            {
                if (m_Port != value)
                    m_Port = value;
            }
        }

        public ThreadPriority Priority
        {
            get
            {
                return m_Priority;
            }
            set
            {
                if (m_Priority != value)
                {
                    m_Priority = value;
                    if (comThread != null)
                        comThread.Priority = m_Priority;
                }
            }
        }

        public int ReadIntervalTimeout
        {
            get
            {
                return m_ReadIntervalTimeout;
            }
            set
            {
                if (m_ReadIntervalTimeout != value)
                {
                    m_ReadIntervalTimeout = value;
                    if (comDevice != IntPtr.Zero)
                        SetTimeouts(comDevice);
                }
            }
        }

        public int ReadTotalTimeoutConstant
        {
            get
            {
                return m_ReadTotalTimeoutConstant;
            }
            set
            {
                if (m_ReadTotalTimeoutConstant != value)
                {
                    m_ReadTotalTimeoutConstant = value;
                    if (comDevice != IntPtr.Zero)
                        SetTimeouts(comDevice);
                }
            }
        }

        public int ReadTotalTimeoutMultiplier
        {
            get
            {
                return m_ReadTotalTimeoutMultiplier;
            }
            set
            {
                if (m_ReadTotalTimeoutMultiplier != value)
                {
                    m_ReadTotalTimeoutMultiplier = value;
                    if (comDevice != IntPtr.Zero)
                        SetTimeouts(comDevice);
                }
            }
        }

        public SerialPort.SerialSoftwareFlowControl SoftwareFlowControl
        {
            get
            {
                return m_SwFlowControl;
            }
            set
            {
                if (m_SwFlowControl != value)
                {
                    m_SwFlowControl = value;
                    if (comDevice != IntPtr.Zero)
                        SetDCBState(comDevice);
                }
            }
        }

        public SerialPort.SerialStopBits StopBits
        {
            get
            {
                return m_StopBits;
            }
            set
            {
                if (m_StopBits != value)
                {
                    if ((value == SerialPort.SerialStopBits.sb1_5Bits) && ((m_DataWidth == SerialPort.SerialDataWidth.dw6Bits) || (m_DataWidth == SerialPort.SerialDataWidth.dw7Bits) || (m_DataWidth == SerialPort.SerialDataWidth.dw8Bits)))
                        throw new Exception("Invalid data-width and stop-bits combination.");
                    if ((value == SerialPort.SerialStopBits.sb2Bits) && (m_DataWidth == SerialPort.SerialDataWidth.dw5Bits))
                        throw new Exception("Invalid data-width and stop-bits combination.");
                    m_StopBits = value;
                    if (comDevice != IntPtr.Zero)
                        SetDCBState(comDevice);
                }
            }
        }

        public int WriteTotalTimeoutConstant
        {
            get
            {
                return m_WriteTotalTimeoutConstant;
            }
            set
            {
                if (m_WriteTotalTimeoutConstant != value)
                {
                    m_WriteTotalTimeoutConstant = value;
                    if (comDevice != IntPtr.Zero)
                        SetTimeouts(comDevice);
                }
            }
        }

        public int WriteTotalTimeoutMultiplier
        {
            get
            {
                return m_WriteTotalTimeoutMultiplier;
            }
            set
            {
                if (m_WriteTotalTimeoutMultiplier != value)
                {
                    m_WriteTotalTimeoutMultiplier = value;
                    if (comDevice != IntPtr.Zero)
                        SetTimeouts(comDevice);
                }
            }
        }

        public SerialPort(IContainer container)
        {
            components = null;
            m_Registered = false;
            comDevice = IntPtr.Zero;
            m_Port = SerialPort.SerialCommPort.COM02;
            m_BaudRate = SerialPort.SerialBaudRate.br004800;
            m_StopBits = SerialPort.SerialStopBits.sb1Bit;
            m_DataWidth = SerialPort.SerialDataWidth.dw8Bits;
            m_ParityBits = SerialPort.SerialParityBits.pbNone;
            m_EnableDTROnOpen = true;
            m_EnableRTSOnOpen = true;
            m_HwFlowControl = SerialPort.SerialHardwareFlowControl.hfNone;
            m_SwFlowControl = SerialPort.SerialSoftwareFlowControl.sfNone;
            m_Delay = 100;
            m_Priority = ThreadPriority.Normal;
            m_InputBuffer = 4096;
            m_OutputBuffer = 4096;
            m_ReadIntervalTimeout = -1;
            m_ReadTotalTimeoutMultiplier = 0;
            m_ReadTotalTimeoutConstant = 0;
            m_WriteTotalTimeoutMultiplier = 100;
            m_WriteTotalTimeoutConstant = 1000;
            m_ConnectedTo = SerialPort.SerialCommPort.None;
            m_IsReceiving = false;
            m_IsSending = false;
            m_LineStatus = 0;
            container.Add(this);
            InitializeComponent();
        }

        public SerialPort()
        {
            components = null;
            m_Registered = false;
            comDevice = IntPtr.Zero;
            m_Port = SerialPort.SerialCommPort.COM02;
            m_BaudRate = SerialPort.SerialBaudRate.br004800;
            m_StopBits = SerialPort.SerialStopBits.sb1Bit;
            m_DataWidth = SerialPort.SerialDataWidth.dw8Bits;
            m_ParityBits = SerialPort.SerialParityBits.pbNone;
            m_EnableDTROnOpen = true;
            m_EnableRTSOnOpen = true;
            m_HwFlowControl = SerialPort.SerialHardwareFlowControl.hfNone;
            m_SwFlowControl = SerialPort.SerialSoftwareFlowControl.sfNone;
            m_Delay = 100;
            m_Priority = ThreadPriority.Normal;
            m_InputBuffer = 4096;
            m_OutputBuffer = 4096;
            m_ReadIntervalTimeout = -1;
            m_ReadTotalTimeoutMultiplier = 0;
            m_ReadTotalTimeoutConstant = 0;
            m_WriteTotalTimeoutMultiplier = 100;
            m_WriteTotalTimeoutConstant = 1000;
            m_ConnectedTo = SerialPort.SerialCommPort.None;
            m_IsReceiving = false;
            m_IsSending = false;
            m_LineStatus = 0;
            InitializeComponent();
            SerialPort.timeBeginPeriod(1);
        }

        public SerialPort(SerialPort.SerialCommPort port)
        {
            components = null;
            m_Registered = false;
            comDevice = IntPtr.Zero;
            m_Port = SerialPort.SerialCommPort.COM02;
            m_BaudRate = SerialPort.SerialBaudRate.br004800;
            m_StopBits = SerialPort.SerialStopBits.sb1Bit;
            m_DataWidth = SerialPort.SerialDataWidth.dw8Bits;
            m_ParityBits = SerialPort.SerialParityBits.pbNone;
            m_EnableDTROnOpen = true;
            m_EnableRTSOnOpen = true;
            m_HwFlowControl = SerialPort.SerialHardwareFlowControl.hfNone;
            m_SwFlowControl = SerialPort.SerialSoftwareFlowControl.sfNone;
            m_Delay = 100;
            m_Priority = ThreadPriority.Normal;
            m_InputBuffer = 4096;
            m_OutputBuffer = 4096;
            m_ReadIntervalTimeout = -1;
            m_ReadTotalTimeoutMultiplier = 0;
            m_ReadTotalTimeoutConstant = 0;
            m_WriteTotalTimeoutMultiplier = 100;
            m_WriteTotalTimeoutConstant = 1000;
            m_ConnectedTo = SerialPort.SerialCommPort.None;
            m_IsReceiving = false;
            m_IsSending = false;
            m_LineStatus = 0;
            InitializeComponent();
            SerialPort.timeBeginPeriod(1);
            m_Port = port;
        }

        public SerialPort(SerialPort.SerialCommPort port, SerialPort.SerialDataWidth dataWidth, SerialPort.SerialStopBits stopBits, SerialPort.SerialParityBits parityBits)
        {
            components = null;
            m_Registered = false;
            comDevice = IntPtr.Zero;
            m_Port = SerialPort.SerialCommPort.COM02;
            m_BaudRate = SerialPort.SerialBaudRate.br004800;
            m_StopBits = SerialPort.SerialStopBits.sb1Bit;
            m_DataWidth = SerialPort.SerialDataWidth.dw8Bits;
            m_ParityBits = SerialPort.SerialParityBits.pbNone;
            m_EnableDTROnOpen = true;
            m_EnableRTSOnOpen = true;
            m_HwFlowControl = SerialPort.SerialHardwareFlowControl.hfNone;
            m_SwFlowControl = SerialPort.SerialSoftwareFlowControl.sfNone;
            m_Delay = 100;
            m_Priority = ThreadPriority.Normal;
            m_InputBuffer = 4096;
            m_OutputBuffer = 4096;
            m_ReadIntervalTimeout = -1;
            m_ReadTotalTimeoutMultiplier = 0;
            m_ReadTotalTimeoutConstant = 0;
            m_WriteTotalTimeoutMultiplier = 100;
            m_WriteTotalTimeoutConstant = 1000;
            m_ConnectedTo = SerialPort.SerialCommPort.None;
            m_IsReceiving = false;
            m_IsSending = false;
            m_LineStatus = 0;
            InitializeComponent();
            SerialPort.timeBeginPeriod(1);
            m_Port = port;
            m_DataWidth = dataWidth;
            m_StopBits = stopBits;
            m_ParityBits = parityBits;
        }

        public SerialPort(SerialPort.SerialCommPort port, SerialPort.SerialDataWidth dataWidth, SerialPort.SerialStopBits stopBits, SerialPort.SerialParityBits parityBits, SerialPort.SerialHardwareFlowControl hwFlowControl, SerialPort.SerialSoftwareFlowControl swFlowControl)
        {
            components = null;
            m_Registered = false;
            comDevice = IntPtr.Zero;
            m_Port = SerialPort.SerialCommPort.COM02;
            m_BaudRate = SerialPort.SerialBaudRate.br004800;
            m_StopBits = SerialPort.SerialStopBits.sb1Bit;
            m_DataWidth = SerialPort.SerialDataWidth.dw8Bits;
            m_ParityBits = SerialPort.SerialParityBits.pbNone;
            m_EnableDTROnOpen = true;
            m_EnableRTSOnOpen = true;
            m_HwFlowControl = SerialPort.SerialHardwareFlowControl.hfNone;
            m_SwFlowControl = SerialPort.SerialSoftwareFlowControl.sfNone;
            m_Delay = 100;
            m_Priority = ThreadPriority.Normal;
            m_InputBuffer = 4096;
            m_OutputBuffer = 4096;
            m_ReadIntervalTimeout = -1;
            m_ReadTotalTimeoutMultiplier = 0;
            m_ReadTotalTimeoutConstant = 0;
            m_WriteTotalTimeoutMultiplier = 100;
            m_WriteTotalTimeoutConstant = 1000;
            m_ConnectedTo = SerialPort.SerialCommPort.None;
            m_IsReceiving = false;
            m_IsSending = false;
            m_LineStatus = 0;
            InitializeComponent();
            SerialPort.timeBeginPeriod(1);
            m_Port = port;
            m_DataWidth = dataWidth;
            m_StopBits = stopBits;
            m_ParityBits = parityBits;
            m_HwFlowControl = hwFlowControl;
            m_SwFlowControl = swFlowControl;
        }

        public SerialPort(SerialPort.SerialCommPort port, SerialPort.SerialDataWidth dataWidth, SerialPort.SerialStopBits stopBits, SerialPort.SerialParityBits parityBits, SerialPort.SerialHardwareFlowControl hwFlowControl, SerialPort.SerialSoftwareFlowControl swFlowControl, bool enableDTROnOpen, bool enableRTSOnOpen)
        {
            components = null;
            m_Registered = false;
            comDevice = IntPtr.Zero;
            m_Port = SerialPort.SerialCommPort.COM02;
            m_BaudRate = SerialPort.SerialBaudRate.br004800;
            m_StopBits = SerialPort.SerialStopBits.sb1Bit;
            m_DataWidth = SerialPort.SerialDataWidth.dw8Bits;
            m_ParityBits = SerialPort.SerialParityBits.pbNone;
            m_EnableDTROnOpen = true;
            m_EnableRTSOnOpen = true;
            m_HwFlowControl = SerialPort.SerialHardwareFlowControl.hfNone;
            m_SwFlowControl = SerialPort.SerialSoftwareFlowControl.sfNone;
            m_Delay = 100;
            m_Priority = ThreadPriority.Normal;
            m_InputBuffer = 4096;
            m_OutputBuffer = 4096;
            m_ReadIntervalTimeout = -1;
            m_ReadTotalTimeoutMultiplier = 0;
            m_ReadTotalTimeoutConstant = 0;
            m_WriteTotalTimeoutMultiplier = 100;
            m_WriteTotalTimeoutConstant = 1000;
            m_ConnectedTo = SerialPort.SerialCommPort.None;
            m_IsReceiving = false;
            m_IsSending = false;
            m_LineStatus = 0;
            InitializeComponent();
            SerialPort.timeBeginPeriod(1);
            m_Port = port;
            m_DataWidth = dataWidth;
            m_StopBits = stopBits;
            m_ParityBits = parityBits;
            m_HwFlowControl = hwFlowControl;
            m_SwFlowControl = swFlowControl;
            m_EnableDTROnOpen = enableDTROnOpen;
            m_EnableRTSOnOpen = enableRTSOnOpen;
        }

        public void ClearInputBuffer()
        {
            SerialPort.PurgeComm(this.comDevice, 8);

        }

        public void ClearOutputBuffer()
        {
            SerialPort.PurgeComm(comDevice, 4);
        }

        public void Close()
        {
            while (this.m_IsSending || this.m_IsReceiving)
            {
            }
            if (this.comDevice != IntPtr.Zero)
            {
                this.OnDisconnected(new ConnectionEventArgs(this.m_ConnectedTo));
                this.comThread.Abort();
                SerialPort.PurgeComm(this.comDevice, 15);
                SerialPort.CloseHandle(this.comDevice);
                this.comDevice = IntPtr.Zero;
                this.m_ConnectedTo = SerialPort.SerialCommPort.None;
            }

        }

        private void DoRegistrationCheck()
        {
            if (!this.m_Registered)
            {
                this.m_Registered = true;
            }

        }

        public bool GetCD()
        {
            bool flag;

            ulong ul = GetLineStatus(comDevice);
            if ((ul & 8) == 1)
                flag = true;
            else
                flag = false;
            return flag;
        }

        public bool GetCTS()
        {
            bool flag;

            ulong ul = GetLineStatus(comDevice);
            if ((ul & 1) == 1)
                flag = true;
            else
                flag = false;
            return flag;
        }

        public bool GetDSR()
        {
            bool flag;

            ulong ul = GetLineStatus(comDevice);
            if ((ul & 2) == 1)
                flag = true;
            else
                flag = false;
            return flag;
        }

        private ulong GetLineStatus(IntPtr hComDevice)
        {
            ulong num1 = 0;
            if (hComDevice == IntPtr.Zero)
            {
                return 0;
            }
            ulong num2 = 0;
            if (!SerialPort.GetCommModemStatus(hComDevice, ref num2))
            {
                return 0;
            }
            if ((num2 & 0x10) != 0)
            {
                num1 &= 1;
            }
            if ((num2 & 0x20) != 0)
            {
                num1 &= 2;
            }
            if ((num2 & 0x40) != 0)
            {
                num1 &= 4;
            }
            if ((num2 & 0x80) != 0)
            {
                num1 &= 8;
            }
            return num1;
        }



        public bool GetRING()
        {
            bool flag;

            ulong ul = GetLineStatus(comDevice);
            if ((ul & 4) == 1)
                flag = true;
            else
                flag = false;
            return flag;
        }

        private void InitializeComponent()
        {
            components = new Container();
        }

        public bool Open()
        {
            //bool flag;

            if (m_Port != m_ConnectedTo)
            {
                DoRegistrationCheck();
                if (m_ConnectedTo != SerialPort.SerialCommPort.None)
                    Close();
                try
                {
                    uint ui = (uint)m_Port;
                    comDevice = SerialPort.CreateFile(@"\\.\COM" + ui.ToString(), 0xc0000000, 0, 0, 3, 0, 0);
                    if (comDevice == IntPtr.Zero)
                    {
                        return false;
                    }
                    if (!SetDCBState(comDevice))
                    {
                        return false;
                    }
                    if (!SetBuffers(comDevice, m_InputBuffer, m_OutputBuffer))
                    {
                        return false;
                    }
                    SetTimeouts(comDevice);
                    ThreadStart threadStart = new ThreadStart(ThreadJob);
                    comThread = new Thread(threadStart);
                    comThread.Priority = m_Priority;
                    comThread.Start();
                    m_ConnectedTo = m_Port;
                    OnConnected(new ConnectionEventArgs(m_Port));
                    return true;
                }
                catch
                {
                    return false;
                }
            }
            return false;
        }

        public int SendASCIIString(string text)
        {
            return this.SendByteArray(SerialPort.StringToASCIIByteArray(text));


        }

        public int SendByteArray(byte[] byteArray)
        {
            int num1 = 0;
            if (this.comDevice == IntPtr.Zero)
            {
                throw new Exception(this.m_Port.ToString() + " is not open.");
            }
            try
            {
                this.m_IsSending = true;
                SerialPort.WriteFile(this.comDevice, byteArray, byteArray.Length, ref num1, 0);
                this.m_IsSending = false;
                if (num1 > 0)
                {
                    this.OnSent(new DataEventArgs(byteArray));
                }
            }
            catch
            {
                this.m_IsSending = false;
                throw new Exception(this.m_Port.ToString() + " is not open.");
            }
            return num1;


        }

        public int SendUnicodeString(string text)
        {
            return SendByteArray(SerialPort.StringToUnicodeByteArray(text));
        }

        public int SendUTF7String(string text)
        {
            return SendByteArray(SerialPort.StringToUTF7ByteArray(text));
        }

        public int SendUTF8String(string text)
        {
            return this.SendByteArray(SerialPort.StringToUTF8ByteArray(text));


        }

        public void SetBreak(bool OnOff)
        {
            uint ui;

            if (OnOff)
                ui = 8;
            else
                ui = 9;
            SerialPort.EscapeCommFunction(comDevice, ui);
        }

        private bool SetBuffers(IntPtr hComDevice, int inputBuffer, int outputBuffer)
        {
            try
            {
                return SerialPort.SetupComm(hComDevice, inputBuffer, outputBuffer);
            }
            catch
            {
                return false;
            }


        }

        private bool SetDCBState(IntPtr hComDevice)
        {
            bool flag;
            SerialPort.DCB dcb;

            try
            {
                dcb = new SerialPort.DCB();
                SerialPort.GetCommState(hComDevice, ref dcb);
                dcb.BaudRate = (int)m_BaudRate;
                dcb.ByteSize = (byte)m_DataWidth;
                dcb.StopBits = (byte)m_StopBits;
                dcb.Parity = (byte)m_ParityBits;
                dcb.Flags = 1;
                if (m_EnableDTROnOpen)
                    dcb.Flags |= (uint)16;
                if (m_EnableRTSOnOpen)
                    dcb.Flags |= (uint)4096;
                switch (m_HwFlowControl)
                {
                    case SerialPort.SerialHardwareFlowControl.hfNone:
                        break;

                    case SerialPort.SerialHardwareFlowControl.hfRTS:
                        dcb.Flags |= (uint)4096;
                        break;

                    case SerialPort.SerialHardwareFlowControl.hfRTSCTS:
                        dcb.Flags = dcb.Flags | 4 | (uint)8192;
                        break;
                }
                switch (m_SwFlowControl)
                {
                    case SerialPort.SerialSoftwareFlowControl.sfNone:
                        break;

                    case SerialPort.SerialSoftwareFlowControl.sfXONXOFF:
                        dcb.Flags = dcb.Flags | 256 | (uint)512;
                        break;
                }
                dcb.XonChar = '\x0011';
                dcb.XoffChar = '\x0013';
                if (SerialPort.SetCommState(hComDevice, ref dcb) != 0)
                {
                    return true;
                }
                flag = false;
            }
            catch
            {
                flag = false;
            }
            return flag;
        }

        public void SetDTR(bool OnOff)
        {
            uint num1;
            if (OnOff)
            {
                num1 = 5;
            }
            else
            {
                num1 = 6;
            }
            SerialPort.EscapeCommFunction(this.comDevice, num1);

        }

        public void SetRTS(bool OnOff)
        {
            uint ui;

            if (OnOff)
                ui = 3;
            else
                ui = 4;
            SerialPort.EscapeCommFunction(comDevice, ui);
        }

        private bool SetTimeouts(IntPtr hComDevice)
        {
            bool flag;
            SerialPort.COMMTIMEOUTS commtimeouts;

            try
            {
                commtimeouts = new SerialPort.COMMTIMEOUTS();
                commtimeouts.ReadIntervalTimeout = m_ReadIntervalTimeout;
                commtimeouts.ReadTotalTimeoutMultiplier = m_ReadTotalTimeoutMultiplier;
                commtimeouts.ReadTotalTimeoutConstant = m_ReadTotalTimeoutConstant;
                commtimeouts.WriteTotalTimeoutMultiplier = m_WriteTotalTimeoutMultiplier;
                commtimeouts.WriteTotalTimeoutConstant = m_WriteTotalTimeoutConstant;
                if (SerialPort.SetCommTimeouts(hComDevice, ref commtimeouts) == 0)
                {
                    return false;
                }
                flag = true;
            }
            catch
            {
                flag = false;
            }
            return flag;
        }

        public void SetXonXoff(bool OnOff)
        {
            uint num1;
            if (OnOff)
            {
                num1 = 2;
            }
            else
            {
                num1 = 1;
            }
            SerialPort.EscapeCommFunction(this.comDevice, num1);

        }

        private void ThreadJob()
        {
            int i2;
            SerialPort.COMSTAT comstat;

            int i1 = 0;
            while (comDevice != IntPtr.Zero && comThread.IsAlive)
            {
                try
                {
                    ulong ul = GetLineStatus(comDevice);
                    if (m_LineStatus != ul)
                    {
                        m_LineStatus = ul;
                        OnLineStatusChanged(new LineStatusEventArgs(ul));
                    }
                    comstat = new SerialPort.COMSTAT();
                    SerialPort.ClearCommError(comDevice, out i2, ref comstat);
                    int i3 = comstat.cbInQue;
                    if ((i3 > 0) && comDevice != IntPtr.Zero && comThread.IsAlive)
                    {
                        byte[] bArr = new byte[i3];
                        m_IsReceiving = true;
                        SerialPort.ReadFile(comDevice, bArr, i3, ref i1, 0);
                        m_IsReceiving = false;
                        if (i1 > 0)
                            OnReceived(new DataEventArgs(bArr));
                    }
                }
                catch
                {
                    m_IsReceiving = false;
                }
                if (comDevice != IntPtr.Zero && comThread.IsAlive)
                    Thread.Sleep(m_Delay);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            if ((this.m_ConnectedTo != SerialPort.SerialCommPort.None) && this.comThread.IsAlive)
            {
                this.comThread.Abort();
            }
            if (this.comDevice != IntPtr.Zero)
            {
                SerialPort.CloseHandle(this.comDevice);
            }
            SerialPort.timeEndPeriod(1);
            base.Dispose(disposing);

        }

        ~SerialPort()
        {
            base.Dispose(false);
        }

        protected virtual void OnConnected(ConnectionEventArgs e)
        {
            if (this.Connected != null)
            {
                this.Connected(this, e);
            }

        }

        protected virtual void OnDisconnected(ConnectionEventArgs e)
        {
            if (Disconnected != null)
                Disconnected(this, e);
        }

        protected virtual void OnLineStatusChanged(LineStatusEventArgs e)
        {
            if (this.LineStatusChanged != null)
            {
                this.LineStatusChanged(this, e);
            }

        }

        protected virtual void OnReceived(DataEventArgs e)
        {
            if (Received != null)
                Received(this, e);
        }

        protected virtual void OnSent(DataEventArgs e)
        {
            if (this.Sent != null)
            {
                this.Sent(this, e);
            }

        }

        public static string ASCIIByteArrayToString(byte[] characters)
        {
            ASCIIEncoding asciiencoding = new ASCIIEncoding();
            return asciiencoding.GetString(characters);
        }

        public static string ByteArrayToDecimalString(byte[] data)
        {
            string s1 = String.Empty;
            for (int i = 0; i < (data.Length - 1); i++)
            {
                s1 += data[i].ToString();
            }
            return s1;
        }

        public static string ByteArrayToHexaString(byte[] data)
        {
            string text1 = string.Empty;
            for (int num1 = 0; num1 < (data.Length - 1); num1++)
            {
                text1 = text1 + data[num1].ToString("x");
            }
            return text1;

        }

        public static bool GetCD(ulong lineStatus)
        {
            if ((lineStatus & 8) == 1)
            {
                return true;
            }
            return false;

        }

        public static bool GetCTS(ulong lineStatus)
        {
            if ((lineStatus & 1) == 1)
            {
                return true;
            }
            return false;


        }

        public static bool GetDSR(ulong lineStatus)
        {
            if ((lineStatus & 2) == 1)
            {
                return true;
            }
            return false;

        }

        public static bool GetRING(ulong lineStatus)
        {
            if ((lineStatus & 4) == 1)
            {
                return true;
            }
            return false;

        }

        public static byte[] StringToASCIIByteArray(string text)
        {
            ASCIIEncoding encoding1 = new ASCIIEncoding();
            return encoding1.GetBytes(text);

        }

        public static byte[] StringToUnicodeByteArray(string text)
        {
            UnicodeEncoding encoding1 = new UnicodeEncoding();
            return encoding1.GetBytes(text);

        }

        public static byte[] StringToUTF7ByteArray(string text)
        {
            UTF7Encoding encoding1 = new UTF7Encoding();
            return encoding1.GetBytes(text);

        }

        public static byte[] StringToUTF8ByteArray(string text)
        {
            UTF8Encoding encoding1 = new UTF8Encoding();
            return encoding1.GetBytes(text);


        }

        public static string UnicodeByteArrayToString(byte[] characters)
        {
            UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
            return unicodeEncoding.GetString(characters);
        }

        public static string UTF7ByteArrayToString(byte[] characters)
        {
            UTF7Encoding utf7Encoding = new UTF7Encoding();
            return utf7Encoding.GetString(characters);
        }

        public static string UTF8ByteArrayToString(byte[] characters)
        {
            UTF8Encoding utf8Encoding = new UTF8Encoding();
            return utf8Encoding.GetString(characters);
        }

        [PreserveSig]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern int ClearCommError(IntPtr hFile, out int lpErrors, ref SerialPort.COMSTAT lpComStat);

        [PreserveSig]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        [PreserveSig]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CreateFile(string lpFileName, uint dwDesiredAccess, uint dwShareMode, int lpSecurityAttributes, uint dwCreationDisposition, int dwFlagsAndAttributes, int hTemplateFile);

        [PreserveSig]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi, SetLastError = true)]
        internal static extern bool EscapeCommFunction(IntPtr hFile, uint dwFunc);

        [PreserveSig]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern bool GetCommModemStatus(IntPtr hObject, ref ulong lpModemStat);

        [PreserveSig]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern int GetCommState(IntPtr hCommDev, ref SerialPort.DCB lpDCB);

        [PreserveSig]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern int PurgeComm(IntPtr hFile, int dwFlags);

        [PreserveSig]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern int ReadFile(IntPtr hFile, byte[] Buffer, int nNumberOfBytesToRead, ref int lpNumberOfBytesRead, int Flags);

        [PreserveSig]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern int SetCommState(IntPtr hCommDev, ref SerialPort.DCB lpDCB);

        [PreserveSig]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern int SetCommTimeouts(IntPtr hFile, ref SerialPort.COMMTIMEOUTS lpCommTimeouts);

        [PreserveSig]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern bool SetupComm(IntPtr hObject, int InBuffer, int OutBuffer);

        [PreserveSig]
        [DllImport("winmm.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi)]
        internal static extern uint timeBeginPeriod(uint period);

        [PreserveSig]
        [DllImport("winmm.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi)]
        internal static extern uint timeEndPeriod(uint period);

        [PreserveSig]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern int WriteFile(IntPtr hFile, byte[] Buffer, int nNumberOfBytesToWrite, ref int lpNumberOfBytesWritten, int Flags);

    } // class SerialPort


}
