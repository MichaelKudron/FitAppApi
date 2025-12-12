using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIt.Application.Interfaces
{
    public interface IBarcodeReaderService
    {
        /// <summary>
        /// Próbuje odczytać kod kreskowy z podanego strumienia obrazu.
        /// Zwraca (barcode, format) albo null, jeśli nie wykryto kodu.
        /// </summary>
        Task<(string barcode, string format)?> ReadAsync(
            Stream imageStream,
            CancellationToken ct = default);
    }

}
