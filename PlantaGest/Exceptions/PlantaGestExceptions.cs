namespace PlantaGest.Exceptions;

public class CasEntiteIntrouvableException(string message) : Exception(message);
public class SuperficieInvalideException(string message) : Exception(message);
public class MontantInvalideException(string message) : Exception(message);
public class QuantiteInvalideException(string message) : Exception(message);
public class DateInvalideException(string message) : Exception(message);
public class BailleurRequisException(string message) : Exception(message);
public class AgriculteurDejaExistantException(string message) : Exception(message);
public class SuppressionImpossibleException(string message) : Exception(message);
