using Streamer.Application.Modelos;
using Streamer.Domain.Usuarios.Factories;
using Streamer.Domain.Usuarios.Repositories;
using Streamer.Domain.Usuarios.ValueObjects;

namespace Streamer.Application.Servicos
{
    public class ContaAplicacaoServico
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public ContaAplicacaoServico(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<Resultado<UsuarioResumo>> Cadastrar(CadastroUsuarioRequisicao requisicao)
        {
            var email = new Email(requisicao.Email);
            var existente = await _usuarioRepository.ObterPorEmail(email);
            if (existente is not null)
                return new(false, "E-mail ja cadastrado.", null);

            var usuario = UsuarioFactory.CriarUsuario(requisicao.Nome, requisicao.Email, requisicao.Senha);
            await _usuarioRepository.Adicionar(usuario);

            return new(true, "Conta criada com sucesso.", new UsuarioResumo(usuario.Id, usuario.Nome, usuario.Email.Valor));
        }

        public async Task<Resultado<UsuarioResumo>> Entrar(LoginRequisicao requisicao)
        {
            var email = new Email(requisicao.Email);
            var usuario = await _usuarioRepository.ObterPorEmail(email);

            if (usuario is null || !usuario.SenhaConfere(requisicao.Senha))
                return new(false, "E-mail ou senha invalidos.", null);

            return new(true, "Login realizado com sucesso.", new UsuarioResumo(usuario.Id, usuario.Nome, usuario.Email.Valor));
        }
    }
}
