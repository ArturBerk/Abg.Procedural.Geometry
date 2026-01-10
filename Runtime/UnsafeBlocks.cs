using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace Abg
{
    internal class UnsafeBlocksDebugView<T> where T : unmanaged
    {
        private UnsafeBlocks<T> Data;

        public UnsafeBlocksDebugView(UnsafeBlocks<T> array)
        {
            Data = array;
        }
        
        public T[] Items
        {
            get
            {
                if (!Data.IsCreated)
                {
                    return default;
                }
                
                var length = Data.Count;
                var dst = new T[length];

                var span = dst.AsSpan();
                Data.CopyTo(span);

                return dst;
            }
        }
    }
    
    [DebuggerTypeProxy(typeof(UnsafeBlocksDebugView<>))]
    internal unsafe struct UnsafeBlocks<T> : IDisposable
        where T : unmanaged
    {
        private int blockSize;
        private readonly AllocatorManager.AllocatorHandle allocator;
        private UnsafeList<Block> blocks;
        private int count;

        public bool IsCreated => blocks.IsCreated;
        public int Count
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return count; }
        }

        public UnsafeBlocks(AllocatorManager.AllocatorHandle allocator, int blockSize = 128) : this()
        {
            this.blockSize = blockSize;
            this.allocator = allocator;
            blocks = new UnsafeList<Block>(32, allocator);
            AddBlock();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void AddBlock()
        {
            blocks.Add(new Block(blockSize, allocator));
        }

        public ref T this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
#if ENABLE_UNITY_COLLECTIONS_CHECKS
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException();
#endif
                return ref blocks[index / blockSize].Data[index % blockSize];
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ref T Add(T value)
        {
            ref var lastBlock = ref blocks.ElementAt(blocks.Length - 1);
            if (lastBlock.Count == lastBlock.Length)
            {
                AddBlock();
                lastBlock = ref blocks.ElementAt(blocks.Length - 1);
            }

            ref var newElement = ref lastBlock.Data[lastBlock.Count++];
            newElement = value;
            count++;
            return ref newElement;
        }

        public void Dispose()
        {
            if (!IsCreated)
                return;
            foreach (var block in blocks)
            {
                block.Dispose();
            }

            blocks.Dispose();
            blocks = default;
            count = 0;
        }

        private struct Block : IDisposable
        {
            public AllocatorManager.AllocatorHandle Allocator;
            public T* Data;
            public int Length;
            public int Count;

            public Block(int length, AllocatorManager.AllocatorHandle allocator)
            {
                Allocator = allocator;
                Length = length;
                Data = AllocatorManager.Allocate<T>(allocator, length);
                Count = 0;
            }

            public void Dispose()
            {
                AllocatorManager.Free(Allocator, Data, Length);
            }
        }

        public void CopyTo(Span<T> span)
        {
            if (span.Length != count)
                throw new InvalidOperationException("Can't copy to span, length is different");
            var offset = 0;
            for (int i = 0; i < blocks.Length; i++)
            {
                ref var block = ref blocks.Ptr[i];
                var copyFrom = new Span<T>(block.Data, block.Count);
                copyFrom.CopyTo(span.Slice(offset));
                offset += block.Count;
            }
        }
    }
}