using System;
using System.Collections.Generic;
using System.Linq; // <-- VERY IMPORTANT: Make sure this is present!
using DotNetNuke.Data;
using DotNetNuke.Framework;

using GIBS.Modules.GIBS_Menu.Components;

namespace GIBS.Modules.GIBS_Menu.Components
{
    public class MenuOptionRepository : ServiceLocator<IMenuOptionRepository, MenuOptionRepository>, IMenuOptionRepository
    {
        private readonly IDataContext _dataContext;

        public MenuOptionRepository() : this(DotNetNuke.Data.DataContext.Instance()) { }

        public MenuOptionRepository(IDataContext dataContext)
        {
            _dataContext = dataContext;
        }

        protected override Func<IMenuOptionRepository> GetFactory()
        {
            return () => new MenuOptionRepository();
        }

        #region Public Methods

        public IEnumerable<MenuOption> GetMenuOptionsByItem(int itemId)
        {
            using (var context = _dataContext)
            {
                var repository = context.GetRepository<MenuOption>();
                // Line 36: This line should work if repository.Get() (parameterless) exists and System.Linq is imported.
                return repository.Get().Where(mo => mo.ItemID == itemId && mo.IsActive);
            }
        }

        public MenuOption GetMenuOption(int optionId)
        {
            using (var context = _dataContext)
            {
                var repository = context.GetRepository<MenuOption>();
                return repository.GetById(optionId);
            }
        }

        public void AddMenuOption(MenuOption menuOption)
        {
            using (var context = _dataContext)
            {
                var repository = context.GetRepository<MenuOption>();
                repository.Insert(menuOption);
            }
        }

        public void UpdateMenuOption(MenuOption menuOption)
        {
            using (var context = _dataContext)
            {
                var repository = context.GetRepository<MenuOption>();
                repository.Update(menuOption);
            }
        }

        public void DeleteMenuOption(int optionId)
        {
            using (var context = _dataContext)
            {
                var repository = context.GetRepository<MenuOption>();
                repository.Delete("WHERE OptionID = @0", optionId);
            }
        }

        public void DeleteMenuOptionsByItem(int itemId)
        {
            using (var context = _dataContext)
            {
                var repository = context.GetRepository<MenuOption>();
                repository.Delete("WHERE ItemID = @0", itemId);
            }
        }

        #endregion
    }

    //public interface IMenuOptionRepository
    //{
    //    IEnumerable<MenuOption> GetMenuOptionsByItem(int itemId);
    //    MenuOption GetMenuOption(int optionId);
    //    void AddMenuOption(MenuOption menuOption);
    //    void UpdateMenuOption(MenuOption menuOption);
    //    void DeleteMenuOption(int optionId);
    //    void DeleteMenuOptionsByItem(int itemId);
    //}
}