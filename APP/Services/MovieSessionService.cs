using APP.Models;
using CORE.Services;
using CORE.Session.Services;

namespace APP.Services
{
    // Temp Movies list kept in the session (guide's UserSessionService).
    public class MovieSessionService
    {
        const string KEY = "MovieSession";

        private readonly SessionService _sessionService;
        private readonly IService<MovieRequest, MovieResponse> _movieService;

        public MovieSessionService(SessionService sessionService,
            IService<MovieRequest, MovieResponse> movieService)
        {
            _sessionService = sessionService;
            _movieService = movieService;
        }

        public List<MovieSessionResponse> Get()
        {
            var sessionMovies = _sessionService
                .Get<List<MovieSessionResponse>>(KEY);
            if (sessionMovies is not null)
            {
                sessionMovies = sessionMovies.Where(
                    sm => sm.AuthenticatedUserId
                        == _sessionService.AuthenticatedUserId)
                            .ToList();
                if (sessionMovies.Count > 0)
                {
                    var minimumRevenueText = sessionMovies
                        .Min(sm => sm.TotalRevenue).ToString("C2");
                    var maximumRevenueText = sessionMovies
                        .Max(sm => sm.TotalRevenue).ToString("C2");
                    var averageRevenueText = sessionMovies
                        .Average(sm => sm.TotalRevenue).ToString("C2");
                    sessionMovies.Add(new MovieSessionResponse
                    {
                        TotalRevenueText = $"<b>Minimum Total Revenue:</b> {minimumRevenueText}, " +
                                           $"<b>Maximum Total Revenue:</b> {maximumRevenueText}, " +
                                           $"<b>Average Total Revenue:</b> {averageRevenueText}"
                    });
                }
                return sessionMovies;
            }
            return new List<MovieSessionResponse>();
        }

        public void Add(int movieId)
        {
            var movie = _movieService.Single(movieId);
            if (movie is not null)
            {
                var sessionMovies = Get();
                if (!sessionMovies.Any(sm => sm.MovieId == movie.Id
                    && sm.AuthenticatedUserId == _sessionService.AuthenticatedUserId))
                {
                    sessionMovies.Add(new MovieSessionResponse
                    {
                        AuthenticatedUserId = _sessionService.AuthenticatedUserId,
                        MovieId = movie.Id,
                        MovieName = movie.Name,
                        TotalRevenue = movie.TotalRevenue,
                        TotalRevenueText = movie.TotalRevenue.ToString("C2")
                    });
                    _sessionService.Set(KEY, sessionMovies);
                }
            }
        }

        public void Remove(int movieId)
        {
            var sessionMovies = Get();
            var sessionMovie = sessionMovies
                .FirstOrDefault(sm => sm.MovieId == movieId
                    && sm.AuthenticatedUserId == _sessionService.AuthenticatedUserId);
            if (sessionMovie is not null)
            {
                sessionMovies.Remove(sessionMovie);
                _sessionService.Set(KEY, sessionMovies);
            }
        }

        public void Clear()
        {
            var sessionMovies = Get();
            sessionMovies.RemoveAll(
                sm => sm.AuthenticatedUserId == _sessionService.AuthenticatedUserId);
            _sessionService.Set(KEY, sessionMovies);
        }
    }
}
