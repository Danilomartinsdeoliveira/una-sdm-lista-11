using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BancoApi.Data;
using GlobalBankApi.Models;
using Microsoft.AspNetCore.Mvc;


namespace GlobalBankApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContasController : ControllerBase
{
    private readonly AppDbContext _context;

    public ContasController(AppDbContext context)
    {
        _context = context;
    }

    // POST: criar conta
    [HttpPost]
    public IActionResult Criar(ContaBancaria conta)
    {
        if (conta.Saldo < 0)
            return BadRequest("O saldo inicial não pode ser negativo para contas internacionais.");

        _context.Contas.Add(conta);
        _context.SaveChanges();

        return Ok(conta);
    }

    // GET: listar contas
    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(_context.Contas.ToList());
    }
}
