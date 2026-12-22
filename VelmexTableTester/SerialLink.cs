using System;
using System.IO.Ports;

namespace VelmexTableTester
{
    public interface ISerialLink : IDisposable
    {
        bool IsOpen { get; }
        string PortName { get; }
        void Open();
        void Close();
        void DiscardIn();
        void Write(string text);
        /// <summary>读一个字符；超时或出错返回 -1。</summary>
        int ReadChar(int timeoutMs);
    }

    public sealed class SerialPortLink : ISerialLink
    {
        private readonly string _port;
        private readonly int _baud;
        private SerialPort _sp;

        public SerialPortLink(string port, int baud)
        {
            _port = port;
            _baud = baud;
        }

        public bool IsOpen { get { return _sp != null && _sp.IsOpen; } }
        public string PortName { get { return _port; } }

        public void Open()
        {
            _sp = new SerialPort(_port, _baud, Parity.None, 8, StopBits.One);
            _sp.Handshake = Handshake.None;
            _sp.ReadTimeout = 500;
            _sp.WriteTimeout = 500;
            _sp.Open();
        }

        public void Close()
        {
            try { if (_sp != null && _sp.IsOpen) _sp.Close(); } catch { }
        }

        public void DiscardIn()
        {
            try { if (_sp != null && _sp.IsOpen) _sp.DiscardInBuffer(); } catch { }
        }

        public void Write(string text)
        {
            if (_sp == null || !_sp.IsOpen) throw new InvalidOperationException("串口未打开");
            _sp.Write(text);
        }

        public int ReadChar(int timeoutMs)
        {
            try
            {
                if (_sp == null || !_sp.IsOpen) return -1;
                _sp.ReadTimeout = timeoutMs < 1 ? 1 : timeoutMs;
                return _sp.ReadChar();
            }
            catch (TimeoutException) { return -1; }
            catch { return -1; }
        }

        public void Dispose()
        {
            Close();
            try { if (_sp != null) _sp.Dispose(); } catch { }
            _sp = null;
        }
    }
}
