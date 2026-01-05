using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Domain.Entities;
using Aplication.DTOs;
using AutoMapper;

namespace Aplication.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Persona <-> PersonaDTOs
            CreateMap<Persona, PersonaDTOs>()
                .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Nombre))
                .ForMember(dest => dest.Apellido, opt => opt.MapFrom(src => src.Apellido))
                .ForMember(dest => dest.Telefono, opt => opt.MapFrom(src => src.Telefono))
                .ReverseMap();

            // Vendedor <-> VendedorDTOs
            CreateMap<Vendedor, VendedorDTOs>()
                .ForMember(dest => dest.Sucursal, opt => opt.MapFrom(src => src.Sucursal))
                .ForMember(dest => dest.FechaContratacion, opt => opt.MapFrom(src => src.FechaContratacion))
                .ForMember(dest => dest.PersonaId, opt => opt.MapFrom(src => src.PersonaId))
                .ForMember(dest => dest.Persona, opt => opt.MapFrom(src => src.Persona))
                .ReverseMap();

            // Cliente <-> ClienteDTOs
            CreateMap<Cliente, ClienteDTOs>()
                .ForMember(dest => dest.Direccion, opt => opt.MapFrom(src => src.Direccion))
                .ForMember(dest => dest.FechaCompra, opt => opt.MapFrom(src => src.FechaCompra))
                .ForMember(dest => dest.PersonaId, opt => opt.MapFrom(src => src.PersonaId))
                .ForMember(dest => dest.Persona, opt => opt.MapFrom(src => src.Persona))
                .ReverseMap();

            // Producto <-> ProductoDTOs
            CreateMap<Producto, ProductoDTOs>()
                .ForMember(dest => dest.Modelo, opt => opt.MapFrom(src => src.Modelo))
                .ForMember(dest => dest.Descripcion, opt => opt.MapFrom(src => src.Descripcion))
                .ForMember(dest => dest.Precio, opt => opt.MapFrom(src => src.Precio))
                .ReverseMap();

            // Serie <-> SerieDTOs
            CreateMap<Serie, SerieDTOs>()
                .ForMember(dest => dest.NumeroSerie, opt => opt.MapFrom(src => src.NumeroSerie))
                .ForMember(dest => dest.ProductoId, opt => opt.MapFrom(src => src.ProductoId))
                .ForMember(dest => dest.Producto, opt => opt.MapFrom(src => src.Producto))
                .ReverseMap();

            // Venta <-> VentaDTOs
            CreateMap<Venta, VentaDTOs>()
                .ForMember(dest => dest.FechaVenta, opt => opt.MapFrom(src => src.FechaVenta))
                .ForMember(dest => dest.MontoTotal, opt => opt.MapFrom(src => src.MontoTotal))
                .ForMember(dest => dest.VendedorId, opt => opt.MapFrom(src => src.VendedorId))
                .ForMember(dest => dest.Vendedor, opt => opt.MapFrom(src => src.Vendedor))
                .ForMember(dest => dest.ClienteId, opt => opt.MapFrom(src => src.ClienteId))
                .ForMember(dest => dest.Cliente, opt => opt.MapFrom(src => src.Cliente))
                .ForMember(dest => dest.SerieId, opt => opt.MapFrom(src => src.SerieId))
                .ForMember(dest => dest.Serie, opt => opt.MapFrom(src => src.Serie))
                .ReverseMap();
        }
    }
}