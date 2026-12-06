using AutoMapper;
using MVC_GymManagement.Entities;
using MVC_GymManagement.ViewModels.Members;
using MVC_GymManagement.ViewModels.MemberShips;
using MVC_GymManagement.ViewModels.Plans;
using MVC_GymManagement.ViewModels.Sessions;
using MVC_GymManagement.ViewModels.Trainers;

namespace MVC_GymManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Organize rules for mapping
            MapMember();
            MapPlan();
            MapMemberShip();
            MapTrainer();
            MapSession();
        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialities.ToString()))
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                // HireDate is stored in BaseEntity.CreatedAt (mapped to the "HireDate" column)
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.CreatedAt));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Specialities, opt => opt.MapFrom(src => src.Specialties))
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialities))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(dest => dest.Specialities, opt => opt.MapFrom(src => src.Specialties))
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    if (dest.Address == null)
                    {
                        dest.Address = new Address();
                    }
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdateddAt = DateTime.Now;
                });
        }


        private void MapMemberShip() 
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(dist => dist.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dist => dist.PlanName, opt => opt.MapFrom(src => src.Plan.Name));

            // EndDate is set in the service from the plan's DurationDays
            CreateMap<CreateMemberShipViewModel, MemberShip>()
                .ForMember(dest => dest.EndDate, opt => opt.Ignore());
        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name));

            CreateMap<CreateSessionViewModel, Session>();

            CreateMap<Session, UpdateSessionViewModel>();

            CreateMap<UpdateSessionViewModel, Session>();
        }

        private void MapMember()
        {
            //Automapper maps properties with matching names automatically

            //CreateMap<Member, MemberViewModel>();
            //CreateMap<Member, MemberViewModel>(MemberList.Destination);
            //CreateMap<Member, MemberViewModel>(MemberList.Source);
            //CreateMap<Member, MemberViewModel>(MemberList.None);

            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender,
                options => options.MapFrom(src => src.Gender.ToString()));

            /*
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
            */
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))

                .ForMember(dest => dest.PlanName,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))

                .ForMember(dest => dest.MembershipStartDate,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))

                .ForMember(dest => dest.MembershipEndDate,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))

                .ForMember(dest => dest.MembershipStatus, opt => opt.Ignore());

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));


            CreateMap<Member, UpdateMemberViewModel>()
                    .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                    .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                    .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    if (dest.Address == null)
                    {
                        dest.Address = new Address();
                    }
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdateddAt = DateTime.Now;
                });
        }

        private void MapPlan()
        {
            //Automapper maps properties with matching names automatically
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(dest => dest.PlanName,
                opt => opt.MapFrom(src => src.Name));

            //Only Description, DurationDays and Price are editable; the plan name is display-only
            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Name, opt => opt.Ignore());
        }
    }
}
