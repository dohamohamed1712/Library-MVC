using AutoMapper;
using Library.MVC.Models.Entities;
using Library.MVC.Models.ViewModels;

namespace Library.MVC.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Book, BookListItemViewModel>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : string.Empty))
            .ForMember(d => d.PublisherName, o => o.MapFrom(s => s.Publisher != null ? s.Publisher.Name : string.Empty))
            .ForMember(d => d.Authors, o => o.MapFrom(s =>
                string.Join(", ", s.BookAuthors.Select(ba => ba.Author.Name))))
            .ForMember(d => d.Initials, o => o.Ignore());

        CreateMap<Book, BookDetailsViewModel>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : string.Empty))
            .ForMember(d => d.PublisherName, o => o.MapFrom(s => s.Publisher != null ? s.Publisher.Name : string.Empty))
            .ForMember(d => d.Authors, o => o.MapFrom(s =>
                s.BookAuthors.Select(ba => ba.Author.Name).ToList()))
            .ForMember(d => d.TimesBorrowed, o => o.MapFrom(s => s.Borrows.Count))
            .ForMember(d => d.IsBorrowedByCurrentUser, o => o.Ignore())
            .ForMember(d => d.RelatedBooks, o => o.Ignore());

        CreateMap<Borrow, BorrowListItemViewModel>()
            .ForMember(d => d.BookTitle, o => o.MapFrom(s => s.Book != null ? s.Book.Title : string.Empty))
            .ForMember(d => d.CoverImagePath, o => o.MapFrom(s => s.Book != null ? s.Book.CoverImagePath : null))
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.FullName : string.Empty))
            .ForMember(d => d.IsOverdue, o => o.MapFrom(s =>
                !s.ReturnedAt.HasValue && s.DueDate.Date < DateTime.UtcNow.Date))
            .ForMember(d => d.DaysLeft, o => o.MapFrom(s =>
                s.ReturnedAt.HasValue ? 0 : Math.Max(0, (s.DueDate.Date - DateTime.UtcNow.Date).Days)))
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.StatusCss, o => o.Ignore());
    }
}
