namespace F.IO.ZipLib.Zip
{
    using System;

    public class RawTaggedData : ITaggedData
    {
        private byte[] data_;
        protected short tag_;

        public RawTaggedData(short tag)
        {
            this.tag_ = tag;
        }

        public byte[] GetData()
        {
            return this.data_;
        }

        public void SetData(byte[] data, int offset, int count)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }
            this.data_ = new byte[count];
            Array.Copy(data, offset, this.data_, 0, count);
        }

        public byte[] Data
        {
            get
            {
                return this.data_;
            }
            set
            {
                this.data_ = value;
            }
        }

        public short TagID
        {
            get
            {
                return this.tag_;
            }
            set
            {
                this.tag_ = value;
            }
        }
    }
}

