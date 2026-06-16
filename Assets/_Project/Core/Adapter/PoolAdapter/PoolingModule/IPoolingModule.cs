using System;

namespace BlackFace.Libraries.Modules.Pooling
{
    public interface IPoolingModule
    {
        public Action ReturnPool { get; set; }
    }
}