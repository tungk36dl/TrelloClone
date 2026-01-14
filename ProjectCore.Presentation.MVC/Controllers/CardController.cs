using Microsoft.AspNetCore.Mvc;
using Trello.Application.UseCases.Cards.Commands.CreateCard;
using Trello.Application.UseCases.Cards.Commands.UpdateCard;
using Trello.Application.UseCases.Cards.Commands.DeleteCard;
using Trello.Application.UseCases.Cards.Commands.MoveCard;
using Trello.Application.UseCases.Cards.Queries.GetCardById;
using Trello.Application.UseCases.Cards.Queries.GetAllCards;
using Trello.Application.UseCases.Cards.Queries.GetDataCards;
using Trello.Presentation.MVC.Authorization;

namespace Trello.Presentation.MVC.Controllers
{
    [Permission("CARD", "INDEX")]
    public class CardController : BaseController
    {
        private readonly ILogger<CardController> _logger;
        private readonly CreateCardHandler _createCardHandler;
        private readonly UpdateCardHandler _updateCardHandler;
        private readonly DeleteCardHandler _deleteCardHandler;
        private readonly MoveCardHandler _moveCardHandler;
        private readonly GetCardByIdHandler _getCardByIdHandler;
        private readonly GetAllCardsHandler _getAllCardsHandler;
        private readonly GetDataCardsHandler _getDataCardsHandler;

        public CardController(
            ILogger<CardController> logger,
            CreateCardHandler createCardHandler,
            UpdateCardHandler updateCardHandler,
            DeleteCardHandler deleteCardHandler,
            MoveCardHandler moveCardHandler,
            GetCardByIdHandler getCardByIdHandler,
            GetAllCardsHandler getAllCardsHandler,
            GetDataCardsHandler getDataCardsHandler)
        {
            _logger = logger;
            _createCardHandler = createCardHandler;
            _updateCardHandler = updateCardHandler;
            _deleteCardHandler = deleteCardHandler;
            _moveCardHandler = moveCardHandler;
            _getCardByIdHandler = getCardByIdHandler;
            _getAllCardsHandler = getAllCardsHandler;
            _getDataCardsHandler = getDataCardsHandler;
        }

        public async Task<IActionResult> Index(Guid boardId, string? titleFilter = null)
        {
            var query = new GetDataCardsQuery
            {
                BoardId = boardId,
                TitleFilter = titleFilter
            };

            var result = await _getDataCardsHandler.Handle(query, CancellationToken.None);
            ViewBag.BoardId = boardId;
            return View(result);
        }

        [HttpGet]
        [Permission("CARD", "CREATE")]
        public IActionResult Create(Guid boardId, Guid columnId)
        {
            var command = new CreateCardCommand
            {
                BoardId = boardId,
                ColumnId = columnId
            };
            return View(command);
        }

        [HttpPost]
        [Permission("CARD", "CREATE")]
        public async Task<IActionResult> Create(CreateCardCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    ModelState.AddModelError("", "Người dùng chưa đăng nhập");
                    return View(command);
                }

                command.CreatorId = CurrentUserId.Value;
                await _createCardHandler.Handle(command, CancellationToken.None);
                return RedirectToAction(nameof(Index), new { boardId = command.BoardId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(command);
            }
        }

        [HttpGet]
        [Permission("CARD", "EDIT")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var card = await _getCardByIdHandler.Handle(
                new GetCardByIdQuery { CardId = id },
                CancellationToken.None);

            if (card == null)
            {
                return NotFound();
            }

            var command = new UpdateCardCommand
            {
                CardId = card.Id,
                Title = card.Title,
                Description = card.Description
            };

            return View(command);
        }

        [HttpPost]
        [Permission("CARD", "EDIT")]
        public async Task<IActionResult> Edit(UpdateCardCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    ModelState.AddModelError("", "Người dùng chưa đăng nhập");
                    return View(command);
                }

                command.UpdatedBy = CurrentUserId.Value;
                await _updateCardHandler.Handle(command, CancellationToken.None);
                
                var card = await _getCardByIdHandler.Handle(
                    new GetCardByIdQuery { CardId = command.CardId },
                    CancellationToken.None);
                
                return RedirectToAction(nameof(Index), new { boardId = card?.BoardId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(command);
            }
        }

        [HttpGet]
        [Permission("CARD", "VIEW")]
        public async Task<IActionResult> Details(Guid id)
        {
            var card = await _getCardByIdHandler.Handle(
                new GetCardByIdQuery { CardId = id },
                CancellationToken.None);

            if (card == null)
            {
                return NotFound();
            }

            return View(card);
        }

        [HttpPost]
        [Permission("CARD", "DELETE")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var card = await _getCardByIdHandler.Handle(
                    new GetCardByIdQuery { CardId = id },
                    CancellationToken.None);

                if (!CurrentUserId.HasValue)
                {
                    return RedirectToLogin();
                }

                await _deleteCardHandler.Handle(
                    new DeleteCardCommand { CardId = id, DeletedBy = CurrentUserId.Value },
                    CancellationToken.None);

                return RedirectToAction(nameof(Index), new { boardId = card?.BoardId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting card");
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [Permission("CARD", "EDIT")]
        public async Task<IActionResult> Move(MoveCardCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    return Json(new { success = false, message = "Người dùng chưa đăng nhập" });
                }

                command.UpdatedBy = CurrentUserId.Value;
                await _moveCardHandler.Handle(command, CancellationToken.None);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error moving card");
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
