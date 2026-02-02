using Microsoft.Extensions.DependencyInjection;
using OnlineAppointment.Application.Admin.Commands;
using OnlineAppointment.Application.Admin.DTOs;
using OnlineAppointment.Application.Admin.Handlers;
using OnlineAppointment.Application.Admin.Queries;
using OnlineAppointment.Application.Admin.Validators;
using OnlineAppointment.Application.Appointment.Commands;
using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Appointment.Handlers;
using OnlineAppointment.Application.Appointment.Queries;
using OnlineAppointment.Application.Appointment.Validators;
using OnlineAppointment.Application.Auth.Commands;
using OnlineAppointment.Application.Auth.Handlers;
using OnlineAppointment.Application.Auth.Validators;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.Commands;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Application.Doctors.Handlers;
using OnlineAppointment.Application.Doctors.Queries;
using OnlineAppointment.Application.Doctors.Validators;
using OnlineAppointment.Application.DoctorScheduleException.Commands;
using OnlineAppointment.Application.DoctorScheduleException.DTOs;
using OnlineAppointment.Application.DoctorScheduleException.Handlers;
using OnlineAppointment.Application.DoctorScheduleException.Queries;
using OnlineAppointment.Application.DoctorScheduleException.Validators;
using OnlineAppointment.Application.DoctorSpecialty.Commands;
using OnlineAppointment.Application.DoctorSpecialty.DTOs;
using OnlineAppointment.Application.DoctorSpecialty.Handlers;
using OnlineAppointment.Application.DoctorSpecialty.Queries;
using OnlineAppointment.Application.DoctorSpecialty.Validator;
using OnlineAppointment.Application.DoctorWorkingHour.Command;
using OnlineAppointment.Application.DoctorWorkingHour.DTOs;
using OnlineAppointment.Application.DoctorWorkingHour.Handlers;
using OnlineAppointment.Application.DoctorWorkingHour.Queries;
using OnlineAppointment.Application.DoctorWorkingHour.Validators;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Application.Specialties.Commands;
using OnlineAppointment.Application.Specialties.DTOs;
using OnlineAppointment.Application.Specialties.Handlers;
using OnlineAppointment.Application.Specialties.Queries;
using OnlineAppointment.Application.Specialties.Validators;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application
{
    public static class DependencyInjections
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            //Auth
            services.AddScoped<ICommandHandler<LoginCommand, Result<string>>, LoginCommandHandler>();

            //Admin
            services.AddScoped<ICommandHandler<ChangeUserStatusCommand, Result<UserResponseDTO>>,ChangeUserStatusCommandHandler>();

            services.AddScoped<ICommandHandler<CreateUserCommand, Result<UserResponseDTO>>, CreateUserCommandHandler>();

            services.AddScoped<ICommandHandler<DeleteUserCommand, Result<string>>, DeleteUserCommandHandler>();

            services.AddScoped<IQueryHandler<GetUserByIdQuery, Result<UserResponseDTO>>, GetUserByIdQueryHandler>();

            services.AddScoped<IQueryHandler<GetUserQuery, Result<List<UserResponseDTO>>>, GetUserQueryHandler>();

            services.AddScoped<ICommandHandler<UpdateUserCommand, Result<UserResponseDTO>>, UpdateUserCommandHandler>();

            //Appointment
            services.AddScoped<ICommandHandler<ChangeAppoinmentStatusCommand, Result<AppointmentResponseDTO>>,ChangeAppointmentStatusCommandHandler>();

            services.AddScoped<ICommandHandler<CreateAppointmentCommand, Result<AppointmentResponseDTO>>,CreateAppointmentCommandHandler>();

            services.AddScoped<IQueryHandler<GetAppointmentQuery, Result<List<AppointmentResponseDTO>>>, GetAppointmentQueryHandler>();

            services.AddScoped<IQueryHandler<GetAppointmentByIdQuery, Result<AppointmentResponseDTO>>, GetAppontmetnByIdQueryHandler>();

            services.AddScoped<IQueryHandler<GetAppointmentsByDoctorIdQuery, Result<List<AppointmentResponseDTO>>>, GetAppointmentByDoctorIdQueryHandler>();

            services.AddScoped<ICommandHandler<UpdateAppointmentCommand, Result<AppointmentResponseDTO>>, UpdateAppointmentCommandHandler>();

            services.AddScoped<IQueryHandler<GetSlotsByDoctorIdAndDateQuery, Result<List<SlotResponseDTO>>>, GetSlotsByDoctorIdAndDateQueryHandler>();

            //Doctors
            services.AddScoped<ICommandHandler<ChangeStatusCommand, Result<DoctorResponseDTO>>, ChangeDoctorsStatusCommandHandler>();

            services.AddScoped<ICommandHandler<CreateDoctorCommand, Result<DoctorResponseDTO>>, CreateDoctorCommandHandler>();

            services.AddScoped<IQueryHandler<GetActiveDoctorQuery, Result<List<DoctorResponseDTO>>>, GetActiveDoctorQueryHandler>();

            services.AddScoped<IQueryHandler<GetDoctorByIdQuery, Result<DoctorResponseDTO>>, GetDoctorByIdQueryHandler>();

            services.AddScoped<IQueryHandler<GetDoctorQuery, Result<List<DoctorResponseDTO>>>, GetDoctorQueryHandler>();

            services.AddScoped<IQueryHandler<GetDoctorsBySpecialtyQuery, Result<List<DoctorResponseDTO>>>, GetDoctorsBySpecialtyQueryHandler>();

            services.AddScoped<ICommandHandler<UpdateDoctorCommand, Result<DoctorResponseDTO>>, UpdateDoctorCommanHandler>();

            //doctor schedule exception
            services.AddScoped<ICommandHandler<CreateDoctorScheduleExceptionCommand, Result<DoctorScheduleExceptionResponseDTO>>, CreateDoctorScheduleExceptionCommandHandler>();

            services.AddScoped<ICommandHandler<DeleteDoctorScheduleExceptionCommand, Result<string>>, DeleteDoctorScheduleExceptionCommandHandler>();

            services.AddScoped<ICommandHandler<UpdateDoctorScheduleExceptionCommand, Result<DoctorScheduleExceptionResponseDTO>>, UpdateDoctorScheduleExceptionCommandHandler>();

            services.AddScoped<IQueryHandler<GetDoctorScheduleExceptionQuery, Result<List<DoctorScheduleExceptionResponseDTO>>>, GetDoctorScheduleExceptionQueryHandler>();

            services.AddScoped<IQueryHandler<GetDoctorScheduleExceptionByIdQuery, Result<DoctorScheduleExceptionResponseDTO>>, GetDoctorScheduleExceptionByIdQueryHandler>();

            //doctor working hour
            services.AddScoped<ICommandHandler<ChangeDoctorWorkingHourStatusCommand, Result<DoctorWorkingHourResponseDTO>>, ChangeDoctorWorkingHourStatusCommandHandler>();

            services.AddScoped<ICommandHandler<CreateDoctorWorkinHourCommand, Result<DoctorWorkingHourResponseDTO>>, CreateDoctorWorkingHourCommandHandler>();

            services.AddScoped<ICommandHandler<DeleteDoctorWorkingHourCommand, Result<string>>, DeleteDoctorWorkingHourCommandHandler>();

            services.AddScoped<ICommandHandler<UpdateDoctorWorkingHourCommand, Result<DoctorWorkingHourResponseDTO>>, UpdateDoctorWorkingHourCommandHandler>();

            services.AddScoped<IQueryHandler<GetDoctorWorkingHourByIdQuery, Result<DoctorWorkingHourResponseDTO>>, GetDoctorWorkingHourByIdQueryHandler>();

            services.AddScoped<IQueryHandler<GetDoctorWorkingHourQuery, Result<List<DoctorWorkingHourResponseDTO>>>, GetDoctorWorkingHourQueryHandler>();

            //specialties
            services.AddScoped<ICommandHandler<ChangeSpecialtyStatusCommand, Result<SpecialtyResponseDTO>>, ChangeSpecilatyStatusCommandHandler>();

            services.AddScoped<ICommandHandler<CreateSpecialtyCommand, Result<SpecialtyResponseDTO>>, CreateSpecialtyCommandHandler>();

            services.AddScoped<IQueryHandler<GetSpecialtiesQuery, Result<List<SpecialtyResponseDTO>>>, GetSpecialtiesQueryHandler>();

            services.AddScoped<IQueryHandler<GetSpecialtyByIdQuery, Result<SpecialtyResponseDTO>>, GetSpecialtyByIdQueryHandler>();

            services.AddScoped<ICommandHandler<UpdateSpecialtyCommand, Result<SpecialtyResponseDTO>>, UpdateSpecialtyCommandHandler>();

            //doctor specialty
            services.AddScoped<ICommandHandler<CreateDoctorSpecialtyCommand, Result<DoctorSpecialtyResponseDTO>>, CreateDoctorSpecialtyCommandHandler>();

            services.AddScoped<ICommandHandler<DeleteDoctorSpecialtyCommand, Result<string>>, DeleteDoctorSpecialyCommandHandler>();

            services.AddScoped<IQueryHandler<GetDoctorSpecialtyQuery, Result<List<DoctorSpecialtyResponseDTO>>>, GetDoctorSpecialtyQueryHandler>();

            //validators
            services.AddScoped<IValidator<CreateUserCommand>, CreateUserValidator>();

            services.AddScoped<IValidator<UpdateUserCommand>, UpdateUserValidator>();

            services.AddScoped<IValidator<CreateAppointmentCommand>,CreateAppointmentValidator>();

            services.AddScoped<IValidator<UpdateAppointmentCommand>, UpdateAppointmentValidator>();

            services.AddScoped<IValidator<CreateDoctorCommand>,CreateDoctorCommandValidator>();

            services.AddScoped<IValidator<UpdateDoctorCommand>, UpdateDoctorCommandValidator>();

            services.AddScoped<IValidator<CreateDoctorScheduleExceptionCommand>, CreateDoctorScheduleExceptionValidator>();

            services.AddScoped<IValidator<UpdateDoctorScheduleExceptionCommand>, UpdateDoctorScheduleExceptionValidator>();

            services.AddScoped<IValidator<CreateDoctorSpecialtyCommand>, CreateDoctorSpecialtyValidator>();

            services.AddScoped<IValidator<CreateDoctorWorkinHourCommand>, CreateDoctorWorkingHourValidator>();

            services.AddScoped<IValidator<UpdateDoctorWorkingHourCommand>, UpdateDoctorWorkingHourValidator>();

            services.AddScoped<IValidator<CreateSpecialtyCommand>, CreateSpecialtyCommandValidator>();

            services.AddScoped<IValidator<UpdateSpecialtyCommand>, UpdateCommandValidatior>();

            services.AddScoped<IValidator<LoginCommand>, LoginCommandValidator>();



































        }
    }
}
