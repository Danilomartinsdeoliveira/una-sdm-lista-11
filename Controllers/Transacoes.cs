using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BancoApi.Data;
using GlobalBankApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace GlobalBankApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransacoesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransacoesController(AppDbContext context)
        {
            _context = context;
        }

        // POST
        [HttpPost]
        public IActionResult RegistrarTransacao([FromBody] Transacao transacao)
        {
            var conta = _context.Contas.FirstOrDefault(c => c.Id == transacao.ContaId);

            if (conta == null)
                return NotFound("Conta não encontrada.");

            if (transacao.Tipo?.ToLower() == "saque")
            {
                if (transacao.Valor > conta.Saldo)
                    return Conflict("Saldo Insuficiente");

                conta.Saldo -= transacao.Valor;
            }
            else if (transacao.Tipo?.ToLower() == "deposito")
            {
                conta.Saldo += transacao.Valor;
            }
            else
            {
                return BadRequest("Tipo inválido");
            }

            if (transacao.Valor > 10000)
            {
                Console.WriteLine($"🚩 ALERTA DE SEGURANÇA: Transação de alto valor detectada para a conta {conta.NumeroConta}!");
            }

            transacao.DataTransacao = DateTime.Now;

            _context.Transacoes.Add(transacao);
            _context.SaveChanges();

            return Ok(transacao);
        }

        // GET extrato
        [HttpGet("extrato/{contaId}")]
        public IActionResult Extrato(int contaId)
        {
            var extrato = _context.Transacoes
                .Where(t => t.ContaId == contaId)
                .OrderBy(t => t.DataTransacao)
                .ToList();

            return Ok(extrato);
        }
    }
}