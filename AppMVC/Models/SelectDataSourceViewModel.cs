using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Models.Interfaces;
using Models.DTO;
using Services.Interfaces;
using Services;
using Models;
using AppMVC.SeidoHelpers;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;

namespace AppMVC.Models
{
    public class SelectDataSourceViewModel
    {
        [BindProperty]
        public FriendsDataSource SelectedDataSource { get; set; }

    }



}