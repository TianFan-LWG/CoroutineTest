using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace CoroutineLibrary
{
    /// <summary>
    /// 携程迭代器代理
    /// </summary>
    public class CoroutineEnumerator
    {
        private IEnumerator _enumerator;
        private IEnumerable _enumerable;
        private CoroutineEnumerator _nextNode;
        public CoroutineEnumerator(IEnumerable enumerable, CoroutineEnumerator nextNode = null)
        {
            _enumerable = enumerable;
            _enumerator = _enumerable.GetEnumerator();
            _nextNode = nextNode;
        }

        public bool MoveNext() => _enumerator.MoveNext();
        public object Current => _enumerator.Current;

        public bool ToNextNode(out CoroutineEnumerator nextNode)
        {
            Dispose();
            nextNode = _nextNode;
            return _nextNode != null;
        }

        public void Dispose()
        {
            (_enumerator as IDisposable)?.Dispose();
            (_enumerable as IDisposable)?.Dispose();
        }
    }
}
