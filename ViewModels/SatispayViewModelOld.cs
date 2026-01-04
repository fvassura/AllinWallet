using AllinWallet.Models;
using AllinWallet.Services;
using AllinWallet.Services.Coverters;
using AllinWallet.Services.SQLite;

namespace AllinWallet.ViewModels
{
    public class SatispayViewModelOld : BaseConvertionListViewModel
    {
        private CsvConverter _converter;

        public SatispayViewModelOld(IStorageService storageService, SQLiteRepository<ConvertedFile> repo, CsvConverter converter) :
            base(storageService, Models.TipoConversione.Csv, "SatispayOld", repo)
        {
            this._converter = converter;

        }

        protected override async Task ConvertiAction(ConvertedFileViewModel item)
        {
            var righeCsvSati = this._converter.ReadCsv(item.InputFile);
            this._converter.WriteCsvModified(item.OutputFile, righeCsvSati);

        }

        protected override string? GetWalletEmailTo(UserSettings settings)
        {
            return settings.EmailSatispay.Trim();
        }
    }



}
